using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;

namespace SDRSharp.Radiosonde
{
    // One map tile source.
    public sealed class TileLayer
    {
        public TileLayer(string id, string urlTemplate, int maxZoom, bool serveExpiredOffline)
        {
            Id = id;
            UrlTemplate = urlTemplate;
            MaxZoom = maxZoom;
            ServeExpiredOffline = serveExpiredOffline;
        }

        public string Id { get; private set; }

        public string UrlTemplate { get; private set; } // {z}, {x}, {y}, {s} (subdomain a/b/c)

        public int MaxZoom { get; private set; }

        // false for tile.openstreetmap.org: its policy does not permit offline use, so a tile whose cache lifetime
        // has passed is served only after the server confirmed or replaced it.
        public bool ServeExpiredOffline { get; private set; }
    }

    // A tile request from the map: filled by a fetch thread, completed on the UI thread.
    public sealed class TileRequest
    {
        public TileLayer Layer { get; set; }
        public int Z { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public object Token { get; set; } // the caller's (the WebView2 deferral and its event args)
        public byte[] Data { get; set; } // PNG, or null = not available
    }

    // Disk cache and download of map tiles. Tiles are fetched only when the map asks for them (no prefetch), with a
    // User-Agent naming the plugin, at most FetchThreads at a time, honouring Cache-Control / Expires (7 days when the
    // server gives neither) and revalidating expired tiles with If-None-Match / If-Modified-Since
    // (operations.osmfoundation.org/policies/tiles). Cache: <folder>\<layer>\<z>\<x>\<y>.png and .meta (expiry
    // ticks, ETag, Last-Modified).
    public sealed class TileService : IDisposable
    {
        public const string UserAgent = "SDRSharp.Radiosonde/1.0";

        private const int FetchThreads = 2;
        private const int MaxPending = 256; // requests waiting for a fetch thread; older ones are answered "not available"
        private static readonly TimeSpan DefaultLifetime = TimeSpan.FromDays(7);
        private static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(15);
        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

        private readonly string _folder;
        private readonly HttpClient _http;
        private readonly object _lock = new object();
        private readonly LinkedList<TileRequest> _pending = new LinkedList<TileRequest>();
        private readonly Queue<TileRequest> _completed = new Queue<TileRequest>();
        private readonly Thread[] _threads = new Thread[FetchThreads];
        private readonly CancellationTokenSource _cancel = new CancellationTokenSource(); // ends a download at Dispose
        private bool _stopping;

        public TileService(string folder)
        {
            _folder = folder;
            var handler = new SocketsHttpHandler();
            handler.AutomaticDecompression = DecompressionMethods.All;
            _http = new HttpClient(handler);
            _http.Timeout = RequestTimeout;
            _http.DefaultRequestVersion = HttpVersion.Version20;
            _http.DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrLower;
            _http.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
            for (var i = 0; i < FetchThreads; i++)
            {
                _threads[i] = new Thread(FetchProc);
                _threads[i].Name = "Radiosonde Tiles";
                _threads[i].IsBackground = true;
                _threads[i].Start();
            }
        }

        // UI thread.
        public void Request(TileRequest request)
        {
            lock (_lock)
            {
                if (_pending.Count >= MaxPending)
                {
                    // The map has moved on: the oldest request is answered without data.
                    var oldest = _pending.First.Value;
                    _pending.RemoveFirst();
                    _completed.Enqueue(oldest);
                }
                _pending.AddLast(request);
                Monitor.Pulse(_lock);
            }
        }

        // UI thread: the next finished request, or null.
        public TileRequest TakeCompleted()
        {
            lock (_lock)
            {
                return _completed.Count > 0 ? _completed.Dequeue() : null;
            }
        }

        private void FetchProc()
        {
            while (true)
            {
                TileRequest request;
                lock (_lock)
                {
                    while (_pending.Count == 0 && !_stopping)
                    {
                        Monitor.Wait(_lock);
                    }
                    if (_stopping)
                    {
                        return;
                    }
                    request = _pending.Last.Value; // newest first: the tiles of the current view
                    _pending.RemoveLast();
                }

                try
                {
                    request.Data = Load(request);
                }
                catch (Exception)
                {
                    // A failed tile is shown empty; the map asks again when it is next in view.
                    request.Data = null;
                }

                lock (_lock)
                {
                    _completed.Enqueue(request);
                }
            }
        }

        private byte[] Load(TileRequest request)
        {
            var layer = request.Layer;
            var directory = Path.Combine(_folder, layer.Id, request.Z.ToString(Invariant), request.X.ToString(Invariant));
            var tilePath = Path.Combine(directory, request.Y.ToString(Invariant) + ".png");
            var metaPath = Path.Combine(directory, request.Y.ToString(Invariant) + ".meta");

            byte[] cached = null;
            var expires = DateTime.MinValue;
            string etag = null;
            string lastModified = null;
            if (File.Exists(tilePath))
            {
                cached = File.ReadAllBytes(tilePath);
                ReadMeta(metaPath, out expires, out etag, out lastModified);
                if (DateTime.UtcNow < expires)
                {
                    return cached;
                }
            }

            var url = layer.UrlTemplate
                .Replace("{s}", "abc".Substring((request.X + request.Y) % 3, 1))
                .Replace("{z}", request.Z.ToString(Invariant))
                .Replace("{x}", request.X.ToString(Invariant))
                .Replace("{y}", request.Y.ToString(Invariant));
            var message = new HttpRequestMessage(HttpMethod.Get, url);
            if (cached != null)
            {
                if (etag != null)
                {
                    message.Headers.TryAddWithoutValidation("If-None-Match", etag);
                }
                if (lastModified != null)
                {
                    message.Headers.TryAddWithoutValidation("If-Modified-Since", lastModified);
                }
            }

            HttpResponseMessage response;
            try
            {
                response = _http.Send(message, _cancel.Token);
            }
            catch (Exception)
            {
                // Offline or the server unreachable.
                return cached != null && layer.ServeExpiredOffline ? cached : null;
            }

            using (response)
            {
                if (response.StatusCode == HttpStatusCode.NotModified && cached != null)
                {
                    WriteMeta(metaPath, Lifetime(response), etag, lastModified);
                    return cached;
                }
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    return cached != null && layer.ServeExpiredOffline ? cached : null;
                }

                byte[] data;
                using (var stream = response.Content.ReadAsStream())
                {
                    using (var memory = new MemoryStream())
                    {
                        stream.CopyTo(memory);
                        data = memory.ToArray();
                    }
                }

                Directory.CreateDirectory(directory);
                var temporary = tilePath + ".tmp";
                File.WriteAllBytes(temporary, data);
                File.Move(temporary, tilePath, true);
                var newEtag = response.Headers.ETag != null ? response.Headers.ETag.ToString() : null;
                var newLastModified = response.Content.Headers.LastModified.HasValue ? response.Content.Headers.LastModified.Value.ToString("R", Invariant) : null;
                WriteMeta(metaPath, Lifetime(response), newEtag, newLastModified);
                return data;
            }
        }

        // Expiry from Cache-Control max-age, else Expires, else DefaultLifetime.
        private static DateTime Lifetime(HttpResponseMessage response)
        {
            var now = DateTime.UtcNow;
            var cacheControl = response.Headers.CacheControl;
            if (cacheControl != null && cacheControl.MaxAge.HasValue)
            {
                return now + cacheControl.MaxAge.Value;
            }
            if (response.Content.Headers.Expires.HasValue)
            {
                return response.Content.Headers.Expires.Value.UtcDateTime;
            }
            return now + DefaultLifetime;
        }

        private static void ReadMeta(string path, out DateTime expires, out string etag, out string lastModified)
        {
            expires = DateTime.MinValue;
            etag = null;
            lastModified = null;
            if (!File.Exists(path))
            {
                return;
            }
            var lines = File.ReadAllLines(path);
            long ticks;
            if (lines.Length > 0 && long.TryParse(lines[0], NumberStyles.Integer, Invariant, out ticks))
            {
                expires = new DateTime(ticks, DateTimeKind.Utc);
            }
            if (lines.Length > 1 && lines[1].Length > 0)
            {
                etag = lines[1];
            }
            if (lines.Length > 2 && lines[2].Length > 0)
            {
                lastModified = lines[2];
            }
        }

        private static void WriteMeta(string path, DateTime expires, string etag, string lastModified)
        {
            File.WriteAllLines(path, new string[] { expires.Ticks.ToString(Invariant), etag == null ? "" : etag, lastModified == null ? "" : lastModified });
        }

        public void Dispose()
        {
            lock (_lock)
            {
                _stopping = true;
                Monitor.PulseAll(_lock);
            }
            _cancel.Cancel();
            for (var i = 0; i < FetchThreads; i++)
            {
                _threads[i].Join();
            }
            _http.Dispose();
            _cancel.Dispose();
        }
    }
}
