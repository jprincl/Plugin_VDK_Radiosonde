using SDRSharp.Common;
using SDRSharp.PanView;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace SDRSharp.Radiosonde
{
    public partial class ProcessorPanel : UserControl
    {
        private const long InputTimeout = 2000; // ms without a PreIF buffer: no input
        private const long SyncTimeout = 3000; // ms without a frame attempt: searching for the sync
        private const string NoValue = "-";

        private SondeProcessor _processor;
        private ISharpControl _control;
        private SondeSnapshot _shownSnapshot;
        private long _shownCreated;
        private Bitmap _resetIcon;
        private Bitmap _exportIcon;
        private Bitmap _folderIcon;
        private Bitmap _exportFolderIcon;
        private Bitmap _mapIcon;
        private MapPanel _mapPanel;

        public ProcessorPanel(SondeProcessor processor, ISharpControl control, MapPanel mapPanel)
        {
            _processor = processor;
            _control = control;
            _mapPanel = mapPanel;

            InitializeComponent();

            this.AutoSize = true;
            this.Dock = DockStyle.Top;

            exportFolderTextBox.Text = _processor.ExportFolder;
            tcpHostTextBox.Text = _processor.Tcp.Host;
            tcpPortNumericUpDown.Value = Math.Min(Math.Max(_processor.Tcp.Port, (int)tcpPortNumericUpDown.Minimum), (int)tcpPortNumericUpDown.Maximum);
            tcpCheckBox.Checked = _processor.Tcp.Enabled;
            toolTip.SetToolTip(mapCheckBox, "Show / hide the map");
            toolTip.SetToolTip(gpxButton, "Export the track of the sonde heard last as GPX");
            toolTip.SetToolTip(kmlButton, "Export the track of the sonde heard last as KML (3D in Google Earth)");
            toolTip.SetToolTip(exportBrowseButton, "Choose the export folder");
            toolTip.SetToolTip(tcpPortNumericUpDown, "TCP port of the receiving program");
            _mapPanel.VisibleChanged += mapPanel_VisibleChanged;
            mapPanel_VisibleChanged(null, null);

            myLatitudeNumericUpDown.Value = Clamp(_processor.ObserverLatitude, myLatitudeNumericUpDown);
            myLongitudeNumericUpDown.Value = Clamp(_processor.ObserverLongitude, myLongitudeNumericUpDown);
            myAltitudeNumericUpDown.Value = Clamp(_processor.ObserverAltitude, myAltitudeNumericUpDown);
            csvLogCheckBox.Checked = _processor.CsvLog;
            debugLogCheckBox.Checked = _processor.DebugLog;
            logFolderTextBox.Text = _processor.LogFolder;
            enableCheckBox.Checked = _processor.Enabled;

            toolTip.SetToolTip(resetButton, "Reset: forget the sonde (calibration, counts, values)");
            toolTip.SetToolTip(exportButton, "Export: save a copy of this session's CSV log");
            toolTip.SetToolTip(browseButton, "Choose the log folder");

            enableCheckBox_ValueChanged(null, null);
            myLatitudeNumericUpDown_ValueChanged(null, null);
            myLongitudeNumericUpDown_ValueChanged(null, null);
            myAltitudeNumericUpDown_ValueChanged(null, null);
            csvLogCheckBox_CheckedChanged(null, null);
            debugLogCheckBox_CheckedChanged(null, null);

            _control.PropertyChanged += control_PropertyChanged;
            ApplyTheme();
        }

        // In a narrow dock the table wraps long values onto two lines. The host sizes this panel from its preferred
        // size, which did not include the wrapped lines (the last rows were cut off): measure the table at the width
        // the panel will have.
        public override Size GetPreferredSize(Size proposedSize)
        {
            var width = proposedSize.Width > 0 && proposedSize.Width < int.MaxValue / 2 ? proposedSize.Width : Width;
            var tableSize = mainTableLayoutPanel.GetPreferredSize(new Size(width - Padding.Horizontal, 0));
            return new Size(width, tableSize.Height + Padding.Vertical);
        }

        public void StopRefresh()
        {
            refreshTimer.Enabled = false;
        }

        private static decimal Clamp(double value, NumericUpDown control)
        {
            var v = (decimal)Math.Round(value, control.DecimalPlaces);
            return Math.Min(Math.Max(v, control.Minimum), control.Maximum);
        }

        private void ApplyTheme()
        {
            var color = _control.ThemeForeColor;
            var resetIcon = IconPainter.Reset(color);
            var exportIcon = IconPainter.Export(color);
            var folderIcon = IconPainter.Folder(color);
            var exportFolderIcon = IconPainter.Folder(color);
            var mapIcon = IconPainter.Map(color);
            resetButton.BackgroundImage = resetIcon;
            exportButton.BackgroundImage = exportIcon;
            browseButton.BackgroundImage = folderIcon;
            exportBrowseButton.BackgroundImage = exportFolderIcon;
            mapCheckBox.BackgroundImage = mapIcon;
            mapCheckBox.FlatAppearance.CheckedBackColor = _control.ThemeIsDark ? ThemeService.DarkButtonColor : ThemeService.LightButtonColor;
            if (_resetIcon != null)
            {
                _resetIcon.Dispose();
                _exportIcon.Dispose();
                _folderIcon.Dispose();
                _exportFolderIcon.Dispose();
                _mapIcon.Dispose();
            }
            _resetIcon = resetIcon;
            _exportIcon = exportIcon;
            _folderIcon = folderIcon;
            _exportFolderIcon = exportFolderIcon;
            _mapIcon = mapIcon;
        }

        private void mapCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _mapPanel.Visible = mapCheckBox.Checked;
        }

        // The host shows / hides the map window too (saved layout, Close All / Open All): the toggle follows it.
        private void mapPanel_VisibleChanged(object sender, EventArgs e)
        {
            mapCheckBox.CheckedChanged -= mapCheckBox_CheckedChanged;
            mapCheckBox.Checked = _mapPanel.Visible;
            mapCheckBox.CheckedChanged += mapCheckBox_CheckedChanged;
        }

        private void gpxButton_Click(object sender, EventArgs e)
        {
            TrackExport.Run(this, _processor, null, false);
        }

        private void kmlButton_Click(object sender, EventArgs e)
        {
            TrackExport.Run(this, _processor, null, true);
        }

        private void exportFolderTextBox_Leave(object sender, EventArgs e)
        {
            _processor.ExportFolder = exportFolderTextBox.Text.Trim();
        }

        private void exportBrowseButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.SelectedPath = _processor.ExportFolder;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    exportFolderTextBox.Text = dialog.SelectedPath;
                    _processor.ExportFolder = dialog.SelectedPath;
                }
            }
        }

        private void tcpCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _processor.Tcp.Enabled = tcpCheckBox.Checked;
        }

        private void tcpHostTextBox_Leave(object sender, EventArgs e)
        {
            var host = tcpHostTextBox.Text.Trim();
            if (host != _processor.Tcp.Host)
            {
                _processor.Tcp.Host = host;
            }
        }

        private void tcpPortNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            if ((int)tcpPortNumericUpDown.Value != _processor.Tcp.Port)
            {
                _processor.Tcp.Port = (int)tcpPortNumericUpDown.Value;
            }
        }

        private void control_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "ThemeIsDark":
                    ApplyTheme();
                    break;
            }
        }

        private void enableCheckBox_ValueChanged(object sender, EventArgs e)
        {
            _processor.Enabled = enableCheckBox.Checked;
            refreshTimer.Enabled = enableCheckBox.Checked;
            if (!enableCheckBox.Checked)
            {
                statusLabel.Text = "Off";
            }
        }

        private void myLatitudeNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            _processor.ObserverLatitude = (double)myLatitudeNumericUpDown.Value;
        }

        private void myLongitudeNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            _processor.ObserverLongitude = (double)myLongitudeNumericUpDown.Value;
        }

        private void myAltitudeNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            _processor.ObserverAltitude = (double)myAltitudeNumericUpDown.Value;
        }

        private void csvLogCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _processor.CsvLog = csvLogCheckBox.Checked;
        }

        private void debugLogCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _processor.DebugLog = debugLogCheckBox.Checked;
        }

        private void logFolderTextBox_Leave(object sender, EventArgs e)
        {
            var folder = logFolderTextBox.Text.Trim();
            if (folder != _processor.LogFolder)
            {
                _processor.LogFolder = folder;
            }
        }

        private void browseButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.SelectedPath = _processor.LogFolder;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    logFolderTextBox.Text = dialog.SelectedPath;
                    _processor.LogFolder = dialog.SelectedPath;
                }
            }
        }

        private void resetButton_Click(object sender, EventArgs e)
        {
            _processor.Reset();
            _shownSnapshot = null;
            _shownCreated = 0;
            ShowFrame(null);
            framesLabel.Text = NoValue;
            correctionsLabel.Text = NoValue;
            crcLabel.Text = NoValue;
            offsetLabel.Text = NoValue;
        }

        private void exportButton_Click(object sender, EventArgs e)
        {
            var source = _processor.CsvPath;
            if (source == null)
            {
                MessageBox.Show(this, "No CSV log is being written: tick CSV Log and wait for a decoded frame.", "Radiosonde Decoder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv";
                dialog.FileName = Path.GetFileName(source);
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                try
                {
                    // The logger keeps the file open for writing and flushes every row: copy what is there now.
                    using (var input = new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        using (var output = new FileStream(dialog.FileName, FileMode.Create, FileAccess.Write))
                        {
                            input.CopyTo(output);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "Export failed: " + ex.Message, "Radiosonde Decoder", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void refreshTimer_Tick(object sender, EventArgs e)
        {
            var logFailure = _processor.LogFailure;
            var csvPath = _processor.CsvPath;
            if (logFailure != null)
            {
                logStatusLabel.Text = "Error: " + logFailure;
            }
            else if (csvPath != null)
            {
                logStatusLabel.Text = Path.GetFileName(csvPath);
            }
            else
            {
                logStatusLabel.Text = NoValue;
            }
            tcpStatusLabel.Text = _processor.Tcp.Status;

            if (!_processor.Enabled)
            {
                var failure = _processor.Failure;
                statusLabel.Text = failure != null ? "Failed: " + failure : "Off";
                return;
            }

            var now = Environment.TickCount64;
            var snapshot = _processor.LastSnapshot;
            if (snapshot != null && (snapshot != _shownSnapshot || snapshot.Created != _shownCreated))
            {
                _shownSnapshot = snapshot;
                _shownCreated = snapshot.Created;
                ShowStatus(snapshot.Status);
                ShowFrame(snapshot.HasFrame ? snapshot.Frame : null);
            }

            if (_processor.RateTooLow)
            {
                statusLabel.Text = "Rate too low (< " + SondeProcessor.MinSampleRate.ToString("0") + " S/s): widen the filter";
            }
            else if (now - _processor.LastInputTime > InputTimeout)
            {
                statusLabel.Text = "No input";
            }
            else if (_shownSnapshot == null || _shownSnapshot.Status.Created == 0 || now - _shownSnapshot.Status.Created > SyncTimeout)
            {
                statusLabel.Text = "Searching for sync";
            }
            else
            {
                statusLabel.Text = _shownSnapshot.Status.FrameOk ? "Synchronized" : "Synchronized, frame errors";
            }

            if (_shownSnapshot != null && _shownSnapshot.HasFrame)
            {
                frameLabel.Text = frameLabel.Tag + " (" + ((now - _shownSnapshot.Frame.Created) * 0.001).ToString("0.0") + " s ago)";
            }
        }

        private void ShowStatus(DecoderStatus status)
        {
            var good = status.GoodFrames;
            var bad = status.BadFrames;
            var corrections = status.TotalCorrections;
            var errors0 = status.RSErrors0;
            var errors1 = status.RSErrors1;
            var crcErrors = status.CrcErrors;
            var offset = status.FrequencyOffset;
            var created = status.Created;

            framesLabel.Text = good.ToString() + " / " + bad.ToString();
            if (created == 0)
            {
                correctionsLabel.Text = NoValue;
                offsetLabel.Text = NoValue;
            }
            else
            {
                correctionsLabel.Text = FormatRS(errors0) + " + " + FormatRS(errors1) + " B (total " + corrections.ToString() + " B)";
                offsetLabel.Text = offset.ToString("+0;-0;0") + " Hz";
            }
            crcLabel.Text = crcErrors.ToString();
        }

        private static string FormatRS(int errors)
        {
            return errors < 0 ? "fail" : errors.ToString();
        }

        // frame null: clears the values.
        private void ShowFrame(SondeFrame frame)
        {
            if (frame == null)
            {
                frameLabel.Tag = "";
                frameLabel.Text = NoValue;
                typeLabel.Text = NoValue;
                serialLabel.Text = NoValue;
                batteryLabel.Text = NoValue;
                burstKillLabel.Text = NoValue;
                timeLabel.Text = NoValue;
                latitudeLabel.Text = NoValue;
                longitudeLabel.Text = NoValue;
                altitudeLabel.Text = NoValue;
                climbLabel.Text = NoValue;
                speedLabel.Text = NoValue;
                headingLabel.Text = NoValue;
                satellitesLabel.Text = NoValue;
                temperatureLabel.Text = NoValue;
                humidityLabel.Text = NoValue;
                dewPointLabel.Text = NoValue;
                pressureLabel.Text = NoValue;
                calibrationLabel.Text = NoValue;
                distanceLabel.Text = NoValue;
                azimuthLabel.Text = NoValue;
                elevationLabel.Text = NoValue;
                return;
            }

            var frameNumber = frame.FrameNumber;
            var model = frame.Model;
            var subtype = frame.Subtype;
            var serial = frame.Serial;
            var encrypted = frame.Encrypted;
            var xdata = frame.XData;
            var battery = frame.BatteryVoltage;
            var burstKill = frame.BurstKillTimer;
            var timeTicks = frame.TimeUtcTicks;
            var latitude = frame.Latitude;
            var longitude = frame.Longitude;
            var altitude = frame.Altitude;
            var climb = frame.ClimbRate;
            var speed = frame.Speed;
            var heading = frame.Heading;
            var satellites = frame.Satellites;
            var temperature = frame.Temperature;
            var humidity = frame.Humidity;
            var dewPoint = frame.DewPoint;
            var pressure = frame.Pressure;
            var pressureEstimated = frame.PressureEstimated;
            var calibration = frame.CalibrationPercent;
            var range = frame.Range;
            var azimuth = frame.Azimuth;
            var elevation = frame.Elevation;

            frameLabel.Tag = "#" + frameNumber.ToString();
            frameLabel.Text = (string)frameLabel.Tag;
            var type = subtype.Length > 0 ? subtype : model;
            if (encrypted)
            {
                type += ", encrypted";
            }
            if (xdata)
            {
                type += ", XDATA";
            }
            typeLabel.Text = type;
            serialLabel.Text = serial.Length > 0 ? serial : NoValue;
            batteryLabel.Text = Format(battery, "0.0", " V");
            if (burstKill < 0)
            {
                burstKillLabel.Text = calibration > 0.0 ? "inactive" : NoValue;
            }
            else
            {
                burstKillLabel.Text = TimeSpan.FromSeconds(burstKill).ToString("h\\:mm\\:ss", CultureInfo.InvariantCulture) + " (h:mm:ss)";
            }
            timeLabel.Text = timeTicks != 0 ? new DateTime(timeTicks, DateTimeKind.Utc).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + " UTC" : NoValue;
            latitudeLabel.Text = Format(latitude, "0.00000", "°");
            longitudeLabel.Text = Format(longitude, "0.00000", "°");
            altitudeLabel.Text = Format(altitude, "0", " m");
            climbLabel.Text = Format(climb, "+0.0;-0.0;0.0", " m/s");
            speedLabel.Text = double.IsNaN(speed) ? NoValue : speed.ToString("0.0") + " m/s (" + (speed * 3.6).ToString("0") + " km/h)";
            headingLabel.Text = Format(heading, "0", "°");
            satellitesLabel.Text = satellites >= 0 ? satellites.ToString() : NoValue;
            temperatureLabel.Text = Format(temperature, "0.0", " °C");
            humidityLabel.Text = Format(humidity, "0", " %");
            dewPointLabel.Text = Format(dewPoint, "0.0", " °C");
            pressureLabel.Text = Format(pressure, "0.0", pressureEstimated ? " hPa (est.)" : " hPa");
            var fragments = (int)Math.Round(calibration * Rs41Calibration.FragmentCount / 100.0);
            calibrationLabel.Text = fragments.ToString() + " / " + Rs41Calibration.FragmentCount.ToString() + " (" + calibration.ToString("0") + " %)";
            if (_processor.ObserverLatitude == 0.0 && _processor.ObserverLongitude == 0.0)
            {
                distanceLabel.Text = "set My Latitude / Longitude";
                azimuthLabel.Text = NoValue;
                elevationLabel.Text = NoValue;
            }
            else
            {
                distanceLabel.Text = Format(range * 0.001, "0.00", " km");
                azimuthLabel.Text = Format(azimuth, "0.0", "°");
                elevationLabel.Text = Format(elevation, "0.0", "°");
            }
        }

        private static string Format(double value, string format, string unit)
        {
            if (double.IsNaN(value))
            {
                return NoValue;
            }
            return value.ToString(format) + unit;
        }
    }
}
