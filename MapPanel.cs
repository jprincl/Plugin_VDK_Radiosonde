using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using SDRSharp.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace SDRSharp.Radiosonde
{
    // Front panel with the map: a WebView2 showing the Leaflet page embedded in the assembly (Map\), served from the
    // virtual host https://radiosonde.local/ together with the tiles (TileService). The browser draws in its own
    // process. The refresh timer sends the page what changed in the TrackStore since the last tick; when the page
    // (re)loads it asks for everything again, so hiding the window loses nothing.
    public partial class MapPanel : UserControl
    {
        private const string HostName = "radiosonde.local";
        private const string PageUrl = "https://" + HostName + "/map.html";

        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;
        private static readonly object LoaderLock = new object();
        private static bool _loaderPathSet; // process-wide: the WebView2 loader path can be set once per process

        private readonly ISharpControl _control;
        private readonly SondeProcessor _processor;
        private readonly string _dataFolder;
        private readonly Dictionary<string, SentState> _sent = new Dictionary<string, SentState>();
        private readonly Dictionary<string, TileLayer> _layers = new Dictionary<string, TileLayer>();
        private WebView2 _webView;
        private TileService _tiles;
        private bool _pageReady;
        private int _sentGeneration = -1;
        private string _sentActive;
        private string _sentObserver;

        private sealed class SentState
        {
            public int Count;
            public int Version = -1;
            public int WindVersion = -1;
            public int Burst = -2;
        }

        private sealed class TileToken
        {
            public CoreWebView2WebResourceRequestedEventArgs Args;
            public CoreWebView2Deferral Deferral;
        }

        // dataFolder: where the tile cache and the browser's profile live (outside Plugins\).
        public MapPanel(ISharpControl control, SondeProcessor processor, string dataFolder)
        {
            _control = control;
            _processor = processor;
            _dataFolder = dataFolder;

            InitializeComponent();

            Text = "Radiosonde Map";
            Visible = false;

            _layers.Add("osm", new TileLayer("osm", "https://tile.openstreetmap.org/{z}/{x}/{y}.png", 19, false));
            _layers.Add("topo", new TileLayer("topo", "https://{s}.tile.opentopomap.org/{z}/{x}/{y}.png", 17, true));

            _control.PropertyChanged += control_PropertyChanged;
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible)
            {
                EnsureWebView();
            }
            refreshTimer.Enabled = Visible;
            tileTimer.Enabled = Visible;
        }

        // Plugin Close.
        public void StopMap()
        {
            refreshTimer.Enabled = false;
            tileTimer.Enabled = false;
            if (_tiles != null)
            {
                _tiles.Dispose();
                _tiles = null;
            }
            if (_webView != null)
            {
                _webView.Dispose();
                _webView = null;
            }
        }

        private void EnsureWebView()
        {
            if (_webView != null)
            {
                return;
            }
            try
            {
                SetLoaderPath(Path.Combine(_dataFolder, "WebView2Loader"));
                _tiles = new TileService(Path.Combine(_dataFolder, "TileCache"));

                _webView = new WebView2();
                _webView.Dock = DockStyle.Fill;
                _webView.Margin = new Padding(0);
                _webView.CreationProperties = new CoreWebView2CreationProperties();
                _webView.CreationProperties.UserDataFolder = Path.Combine(_dataFolder, "WebView2");
                _webView.CoreWebView2InitializationCompleted += webView_CoreWebView2InitializationCompleted;
                mainTableLayoutPanel.Controls.Add(_webView, 0, 0);
                _webView.EnsureCoreWebView2Async();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        // The loader DLL is embedded and written outside Plugins\, where SDR# would try to load it as a plugin.
        private static void SetLoaderPath(string folder)
        {
            lock (LoaderLock)
            {
                if (_loaderPathSet)
                {
                    return;
                }
                Directory.CreateDirectory(folder);
                var path = Path.Combine(folder, "WebView2Loader.dll");
                using (var resource = typeof(MapPanel).Assembly.GetManifestResourceStream("WebView2Loader.dll"))
                {
                    if (!File.Exists(path) || new FileInfo(path).Length != resource.Length)
                    {
                        using (var file = new FileStream(path, FileMode.Create, FileAccess.Write))
                        {
                            resource.CopyTo(file);
                        }
                    }
                }
                CoreWebView2Environment.SetLoaderDllFolderPath(folder);
                _loaderPathSet = true;
            }
        }

        private void ShowError(string message)
        {
            errorLabel.Text = "Map unavailable: " + message;
            errorLabel.Visible = true;
        }

        private void webView_CoreWebView2InitializationCompleted(object sender, CoreWebView2InitializationCompletedEventArgs e)
        {
            if (!e.IsSuccess)
            {
                ShowError(e.InitializationException != null ? e.InitializationException.Message : "WebView2 did not start");
                return;
            }

            var core = _webView.CoreWebView2;
            core.Settings.AreDefaultContextMenusEnabled = false;
            core.Settings.IsStatusBarEnabled = false;
            core.Settings.AreDevToolsEnabled = false;
            core.Settings.IsZoomControlEnabled = false;
            core.AddWebResourceRequestedFilter("https://" + HostName + "/*", CoreWebView2WebResourceContext.All);
            core.WebResourceRequested += core_WebResourceRequested;
            core.WebMessageReceived += core_WebMessageReceived;
            core.NavigationStarting += core_NavigationStarting;
            core.Navigate(PageUrl);
        }

        private void core_NavigationStarting(object sender, CoreWebView2NavigationStartingEventArgs e)
        {
            // A reload: the page asks for everything again with "ready".
            _pageReady = false;
            if (!e.Uri.StartsWith("https://" + HostName + "/", StringComparison.OrdinalIgnoreCase))
            {
                e.Cancel = true;
            }
        }

        // UI thread (WebView2 raises its events on the thread that created it).
        private void core_WebResourceRequested(object sender, CoreWebView2WebResourceRequestedEventArgs e)
        {
            var environment = _webView.CoreWebView2.Environment;
            Uri uri;
            if (!Uri.TryCreate(e.Request.Uri, UriKind.Absolute, out uri))
            {
                e.Response = environment.CreateWebResourceResponse(null, 400, "Bad Request", "");
                return;
            }
            var path = uri.AbsolutePath;

            if (path.StartsWith("/tiles/", StringComparison.Ordinal))
            {
                var request = ParseTile(path);
                if (request == null || _tiles == null)
                {
                    e.Response = environment.CreateWebResourceResponse(null, 404, "Not Found", "");
                    return;
                }
                var token = new TileToken();
                token.Args = e;
                token.Deferral = e.GetDeferral();
                request.Token = token;
                _tiles.Request(request);
                return;
            }

            var stream = typeof(MapPanel).Assembly.GetManifestResourceStream("Map." + path.TrimStart('/').Replace('/', '\\'));
            if (stream == null)
            {
                e.Response = environment.CreateWebResourceResponse(null, 404, "Not Found", "");
                return;
            }
            e.Response = environment.CreateWebResourceResponse(stream, 200, "OK", "Content-Type: " + ContentType(path) + "\r\nCache-Control: no-store");
        }

        // /tiles/<layer>/<z>/<x>/<y>.png with z, x, y in range; null otherwise.
        private TileRequest ParseTile(string path)
        {
            var parts = path.Split('/');
            if (parts.Length != 6 || !parts[5].EndsWith(".png", StringComparison.Ordinal))
            {
                return null;
            }
            TileLayer layer;
            int z;
            int x;
            int y;
            if (!_layers.TryGetValue(parts[2], out layer)
                || !int.TryParse(parts[3], NumberStyles.None, Invariant, out z)
                || !int.TryParse(parts[4], NumberStyles.None, Invariant, out x)
                || !int.TryParse(parts[5].Substring(0, parts[5].Length - 4), NumberStyles.None, Invariant, out y))
            {
                return null;
            }
            if (z > layer.MaxZoom || x >= (1 << z) || y >= (1 << z))
            {
                return null;
            }
            var request = new TileRequest();
            request.Layer = layer;
            request.Z = z;
            request.X = x;
            request.Y = y;
            return request;
        }

        private static string ContentType(string path)
        {
            switch (Path.GetExtension(path).ToLowerInvariant())
            {
                case ".html":
                    return "text/html; charset=utf-8";

                case ".js":
                    return "text/javascript; charset=utf-8";

                case ".css":
                    return "text/css; charset=utf-8";

                case ".png":
                    return "image/png";

                default:
                    return "application/octet-stream";
            }
        }

        // Completes the tile requests the fetch threads have finished.
        private void tileTimer_Tick(object sender, EventArgs e)
        {
            if (_tiles == null || _webView == null || _webView.CoreWebView2 == null)
            {
                return;
            }
            var environment = _webView.CoreWebView2.Environment;
            TileRequest request;
            while ((request = _tiles.TakeCompleted()) != null)
            {
                var token = (TileToken)request.Token;
                try
                {
                    if (request.Data != null)
                    {
                        token.Args.Response = environment.CreateWebResourceResponse(new MemoryStream(request.Data), 200, "OK", "Content-Type: image/png\r\nCache-Control: no-store");
                    }
                    else
                    {
                        token.Args.Response = environment.CreateWebResourceResponse(null, 404, "Not Found", "");
                    }
                    token.Deferral.Complete();
                }
                catch (Exception)
                {
                    // The page that asked for the tile is gone (reload, close): nothing to answer.
                }
            }
        }

        private void core_WebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            string command;
            string serial = null;
            try
            {
                using (var document = JsonDocument.Parse(e.WebMessageAsJson))
                {
                    command = document.RootElement.GetProperty("cmd").GetString();
                    JsonElement serialElement;
                    if (document.RootElement.TryGetProperty("serial", out serialElement) && serialElement.ValueKind == JsonValueKind.String)
                    {
                        serial = serialElement.GetString();
                    }
                }
            }
            catch (Exception)
            {
                return;
            }

            switch (command)
            {
                case "ready":
                    _pageReady = true;
                    _sent.Clear();
                    _sentGeneration = -1;
                    _sentActive = null;
                    _sentObserver = null;
                    SendTheme();
                    refreshTimer_Tick(null, null);
                    break;

                case "clear":
                    if (MessageBox.Show(this, "Clear the tracks of all sondes?", "Radiosonde Map", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        _processor.Tracks.Clear();
                        refreshTimer_Tick(null, null);
                    }
                    break;

                case "gpx":
                    TrackExport.Run(this, _processor, string.IsNullOrEmpty(serial) ? null : serial, false);
                    break;

                case "kml":
                    TrackExport.Run(this, _processor, string.IsNullOrEmpty(serial) ? null : serial, true);
                    break;
            }
        }

        private void control_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "ThemeIsDark":
                    SendTheme();
                    break;
            }
        }

        private void SendTheme()
        {
            if (_pageReady && _webView != null && _webView.CoreWebView2 != null)
            {
                _webView.CoreWebView2.PostWebMessageAsJson("{\"type\":\"theme\",\"dark\":" + (_control.ThemeIsDark ? "true" : "false") + "}");
            }
        }

        // Sends what changed: a reset after a clear, new points, phase / burst / wind changes, the active sonde, the
        // observer. The store is read under its lock (references and numbers only); JSON is built after it.
        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            if (!_pageReady || _webView == null || _webView.CoreWebView2 == null)
            {
                return;
            }
            var core = _webView.CoreWebView2;
            var store = _processor.Tracks;
            var messages = new List<string>();
            var newPoints = new List<KeyValuePair<string, TrackPoint[]>>();
            var trackStates = new List<TrackState>();
            string active;
            var reset = false;

            lock (store.SyncRoot)
            {
                if (store.Generation != _sentGeneration)
                {
                    reset = true;
                    _sentGeneration = store.Generation;
                    _sent.Clear();
                    _sentActive = null;
                }
                var tracks = store.Tracks;
                for (var i = 0; i < tracks.Count; i++)
                {
                    var track = tracks[i];
                    SentState sent;
                    if (!_sent.TryGetValue(track.Serial, out sent))
                    {
                        sent = new SentState();
                        _sent.Add(track.Serial, sent);
                    }
                    var count = track.Points.Count;
                    if (count > sent.Count)
                    {
                        var points = new TrackPoint[count - sent.Count];
                        track.Points.CopyTo(sent.Count, points, 0, points.Length);
                        newPoints.Add(new KeyValuePair<string, TrackPoint[]>(track.Serial, points));
                        sent.Count = count;
                    }
                    if (track.Version != sent.Version || track.Wind.Version != sent.WindVersion || track.BurstIndex != sent.Burst)
                    {
                        sent.Version = track.Version;
                        sent.WindVersion = track.Wind.Version;
                        sent.Burst = track.BurstIndex;
                        trackStates.Add(TrackState.Take(track));
                    }
                }
                active = store.ActiveSerial;
            }

            if (reset)
            {
                messages.Add("{\"type\":\"reset\"}");
            }
            // The active sonde first: the page zooms to its first fix when the points arrive.
            if (active != _sentActive)
            {
                _sentActive = active;
                messages.Add("{\"type\":\"active\",\"serial\":" + JsonString(active) + "}");
            }
            for (var i = 0; i < newPoints.Count; i++)
            {
                messages.Add(PointsMessage(newPoints[i].Key, newPoints[i].Value));
            }
            for (var i = 0; i < trackStates.Count; i++)
            {
                messages.Add(trackStates[i].ToJson());
            }
            var observer = ObserverMessage();
            if (observer != _sentObserver)
            {
                _sentObserver = observer;
                messages.Add(observer);
            }

            for (var i = 0; i < messages.Count; i++)
            {
                core.PostWebMessageAsJson(messages[i]);
            }
        }

        private string ObserverMessage()
        {
            var latitude = _processor.ObserverLatitude;
            var longitude = _processor.ObserverLongitude;
            if (latitude == 0.0 && longitude == 0.0)
            {
                return "{\"type\":\"observer\",\"set\":false}";
            }
            return "{\"type\":\"observer\",\"set\":true,\"lat\":" + latitude.ToString("0.000000", Invariant) + ",\"lon\":" + longitude.ToString("0.000000", Invariant)
                + ",\"alt\":" + _processor.ObserverAltitude.ToString("0.0", Invariant) + "}";
        }

        private static string PointsMessage(string serial, TrackPoint[] points)
        {
            var sb = new StringBuilder(64 + points.Length * 140);
            sb.Append("{\"type\":\"points\",\"serial\":").Append(JsonString(serial)).Append(",\"pts\":[");
            for (var i = 0; i < points.Length; i++)
            {
                var p = points[i];
                if (i > 0)
                {
                    sb.Append(',');
                }
                sb.Append('[');
                if (p.TimeUtcTicks != 0)
                {
                    sb.Append('"').Append(new DateTime(p.TimeUtcTicks, DateTimeKind.Utc).ToString("yyyy-MM-ddTHH:mm:ssZ", Invariant)).Append('"');
                }
                else
                {
                    sb.Append("null");
                }
                AppendNumber(sb, p.Latitude, "0.000000");
                AppendNumber(sb, p.Longitude, "0.000000");
                AppendNumber(sb, p.Altitude, "0.0");
                AppendNumber(sb, p.ClimbRate, "0.0");
                AppendNumber(sb, p.Speed, "0.0");
                AppendNumber(sb, p.Heading, "0");
                AppendNumber(sb, p.Temperature, "0.0");
                AppendNumber(sb, p.Humidity, "0.0");
                AppendNumber(sb, p.Pressure, "0.0");
                sb.Append(',').Append(p.PressureEstimated ? '1' : '0');
                sb.Append(',').Append(p.Satellites >= 0 ? p.Satellites.ToString(Invariant) : "null");
                AppendNumber(sb, p.BatteryVoltage, "0.0");
                sb.Append(',').Append(p.FrameNumber.ToString(Invariant));
                sb.Append(']');
            }
            sb.Append("]}");
            return sb.ToString();
        }

        private static void AppendNumber(StringBuilder sb, double value, string format)
        {
            sb.Append(',');
            sb.Append(double.IsNaN(value) ? "null" : value.ToString(format, Invariant));
        }

        private static string JsonString(string value)
        {
            return JsonSerializer.Serialize(value == null ? "" : value);
        }

        // Phase, burst and wind of a track, copied under the store's lock.
        private sealed class TrackState
        {
            private string _serial;
            private FlightPhase _phase;
            private int _burst;
            private double _maxAltitude;
            private readonly List<double[]> _wind = new List<double[]>();

            public static TrackState Take(SondeTrack track)
            {
                var state = new TrackState();
                state._serial = track.Serial;
                state._phase = track.Phase;
                state._burst = track.BurstIndex;
                state._maxAltitude = track.MaxAltitudeIndex >= 0 ? track.Points[track.MaxAltitudeIndex].Altitude : double.NaN;
                for (var layer = 0; layer < WindProfile.LayerCount; layer++)
                {
                    double speed;
                    double direction;
                    int count;
                    if (track.Wind.Get(layer, out speed, out direction, out count))
                    {
                        state._wind.Add(new double[] { layer, speed, direction, count });
                    }
                }
                return state;
            }

            public string ToJson()
            {
                var sb = new StringBuilder(128 + _wind.Count * 32);
                sb.Append("{\"type\":\"track\",\"serial\":").Append(JsonString(_serial));
                sb.Append(",\"phase\":\"").Append(_phase.ToString().ToLowerInvariant()).Append('"');
                sb.Append(",\"burst\":").Append(_burst.ToString(Invariant));
                sb.Append(",\"maxAlt\":").Append(double.IsNaN(_maxAltitude) ? "null" : _maxAltitude.ToString("0.0", Invariant));
                sb.Append(",\"wind\":[");
                for (var i = 0; i < _wind.Count; i++)
                {
                    if (i > 0)
                    {
                        sb.Append(',');
                    }
                    var w = _wind[i];
                    sb.Append('[').Append(w[0].ToString("0", Invariant)).Append(',').Append(w[1].ToString("0.0", Invariant)).Append(',')
                        .Append(w[2].ToString("0", Invariant)).Append(',').Append(w[3].ToString("0", Invariant)).Append(']');
                }
                sb.Append("]}");
                return sb.ToString();
            }
        }
    }
}
