using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace SDRSharp.Radiosonde
{
    // Writes the CSV log (one row per decoded frame) and the debug log (one line per frame attempt, per decoder event
    // and per note of the track model). Dispatcher thread. Files: <folder>\<stem>.csv and <folder>\<stem>_debug.txt,
    // the stem chosen when the first file of a session opens.
    public unsafe sealed class SondeLogger : IRecordSink
    {
        private const string CsvHeader = "time_utc,frame,lat,lon,alt_m,climb_m_s,speed_m_s,heading_deg,temp_c,rh_pct,pressure_hpa,pressure_estimated,sats,battery_v";

        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

        private volatile bool _csvEnabled;
        private volatile bool _debugEnabled;
        private volatile string _folder = "";
        private volatile string _csvPath;
        private volatile string _failure;
        private volatile int _settingsVersion;

        // Dispatcher thread state.
        private StreamWriter _csvWriter;
        private StreamWriter _debugWriter;
        private string _stem;
        private string _openFolder;
        private int _failedVersion = -1;

        public bool CsvEnabled
        {
            get { return _csvEnabled; }
            set
            {
                _csvEnabled = value;
                SettingsChanged();
            }
        }

        public bool DebugEnabled
        {
            get { return _debugEnabled; }
            set
            {
                _debugEnabled = value;
                SettingsChanged();
            }
        }

        public string Folder
        {
            get { return _folder; }
            set
            {
                _folder = value == null ? "" : value;
                SettingsChanged();
            }
        }

        // The CSV file being written, or null.
        public string CsvPath => _csvPath;

        // The last file error, or null; cleared by a settings change.
        public string Failure => _failure;

        private void SettingsChanged()
        {
            var version = _settingsVersion;
            _settingsVersion = version < int.MaxValue ? version + 1 : 0;
            _failure = null;
        }

        public void Handle(ref LogRecord record)
        {
            if (!Begin())
            {
                return;
            }
            Run(record.Kind == LogRecord.KindAttempt && record.HasFrame != 0 ? FormatCsv(ref record) : null, FormatDebug(ref record));
        }

        // Dispatcher thread: one free-text line in the debug log (track model events).
        public void Note(string text)
        {
            if (!Begin())
            {
                return;
            }
            Run(null, DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ", Invariant) + " " + text);
        }

        public void Stop()
        {
            CloseFiles();
            _stem = null;
        }

        // False while a file error waits for a settings change.
        private bool Begin()
        {
            return _settingsVersion != _failedVersion;
        }

        private void Run(string csvLine, string debugLine)
        {
            var version = _settingsVersion;
            try
            {
                UpdateFiles();
                if (_debugWriter != null && debugLine != null)
                {
                    _debugWriter.WriteLine(debugLine);
                    _debugWriter.Flush();
                }
                if (_csvWriter != null && csvLine != null)
                {
                    _csvWriter.WriteLine(csvLine);
                    _csvWriter.Flush();
                }
            }
            catch (Exception ex)
            {
                // A file error stops the logging until the user changes a log setting; decoding goes on.
                _failure = ex.Message;
                _failedVersion = version;
                CloseFiles();
            }
        }

        private void UpdateFiles()
        {
            var folder = _folder;
            if (_openFolder != folder)
            {
                CloseFiles();
                _stem = null;
                _openFolder = folder;
            }

            if (_csvEnabled && _csvWriter == null)
            {
                var path = Path.Combine(folder, Stem() + ".csv");
                _csvWriter = OpenWriter(path);
                _csvWriter.WriteLine(CsvHeader);
                _csvPath = path;
            }
            else if (!_csvEnabled && _csvWriter != null)
            {
                _csvWriter.Dispose();
                _csvWriter = null;
                _csvPath = null;
            }

            if (_debugEnabled && _debugWriter == null)
            {
                _debugWriter = OpenWriter(Path.Combine(folder, Stem() + "_debug.txt"));
            }
            else if (!_debugEnabled && _debugWriter != null)
            {
                _debugWriter.Dispose();
                _debugWriter = null;
            }
        }

        private string Stem()
        {
            if (_stem == null)
            {
                _stem = "Radiosonde_" + DateTime.UtcNow.ToString("yyyyMMdd_HHmmss", Invariant);
            }
            return _stem;
        }

        private static StreamWriter OpenWriter(string path)
        {
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }
            var stream = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
            return new StreamWriter(stream, new UTF8Encoding(false));
        }

        private void CloseFiles()
        {
            if (_csvWriter != null)
            {
                _csvWriter.Dispose();
                _csvWriter = null;
            }
            if (_debugWriter != null)
            {
                _debugWriter.Dispose();
                _debugWriter = null;
            }
            _csvPath = null;
            _openFolder = null;
        }

        private static string FormatCsv(ref LogRecord r)
        {
            var sb = new StringBuilder(160);
            if (r.TimeUtcTicks != 0)
            {
                sb.Append(new DateTime(r.TimeUtcTicks, DateTimeKind.Utc).ToString("yyyy-MM-ddTHH:mm:ssZ", Invariant));
            }
            sb.Append(',').Append(r.FrameNumber.ToString(Invariant));
            AppendValue(sb, r.Latitude, "0.000000");
            AppendValue(sb, r.Longitude, "0.000000");
            AppendValue(sb, r.Altitude, "0.0");
            AppendValue(sb, r.ClimbRate, "0.0");
            AppendValue(sb, r.Speed, "0.0");
            AppendValue(sb, r.Heading, "0.0");
            AppendValue(sb, r.Temperature, "0.0");
            AppendValue(sb, r.Humidity, "0.0");
            AppendValue(sb, r.Pressure, "0.0");
            sb.Append(',');
            if (!double.IsNaN(r.Pressure))
            {
                sb.Append(r.PressureEstimated != 0 ? '1' : '0');
            }
            sb.Append(',');
            if (r.Satellites >= 0)
            {
                sb.Append(r.Satellites.ToString(Invariant));
            }
            AppendValue(sb, r.BatteryVoltage, "0.0");
            return sb.ToString();
        }

        private static void AppendValue(StringBuilder sb, double value, string format)
        {
            sb.Append(',');
            if (!double.IsNaN(value))
            {
                sb.Append(value.ToString(format, Invariant));
            }
        }

        private static string FormatDebug(ref LogRecord r)
        {
            var sb = new StringBuilder(200);
            sb.Append(new DateTime(r.ReceivedUtcTicks, DateTimeKind.Utc).ToString("yyyy-MM-ddTHH:mm:ss.fffZ", Invariant));
            switch (r.Kind)
            {
                case LogRecord.KindRestart:
                    sb.Append(" restart: input rate ").Append(r.SampleRate.ToString("0.0", Invariant)).Append(" S/s, sync dropped");
                    return sb.ToString();

                case LogRecord.KindReset:
                    sb.Append(" reset by the user: calibration and counts cleared");
                    return sb.ToString();

                case LogRecord.KindOverflow:
                    sb.Append(" input ring full: samples lost, sync dropped");
                    return sb.ToString();
            }

            sb.Append(" sync errors=").Append(r.SyncErrors.ToString(Invariant)).Append("/64");
            sb.Append(r.Inverted != 0 ? " inverted" : " normal");
            sb.Append(r.Extended != 0 ? " extended" : " standard");
            sb.Append(" offset=").Append(r.FrequencyOffset.ToString("+0;-0", Invariant)).Append(" Hz");
            sb.Append(" RS cw1=").Append(FormatRS(r.RSErrors0)).Append(" cw2=").Append(FormatRS(r.RSErrors1));
            sb.Append(r.FrameOk != 0 ? " frame OK" : " frame BAD");
            if (r.HasFrame != 0)
            {
                sb.Append(" #").Append(r.FrameNumber.ToString(Invariant));
            }
            sb.Append(" blocks:");
            var listed = r.BlockCount < DecoderStatus.MaxBlocks ? r.BlockCount : DecoderStatus.MaxBlocks;
            for (var i = 0; i < listed; i++)
            {
                sb.Append(' ').Append(r.BlockTypes[i].ToString("X2", Invariant));
                sb.Append('(').Append(r.BlockLengths[i].ToString(Invariant)).Append(')');
                sb.Append(r.BlockCrcOk[i] != 0 ? ":OK" : ":CRC");
            }
            if (r.BlockCount > listed)
            {
                sb.Append(" +").Append((r.BlockCount - listed).ToString(Invariant)).Append(" more");
            }
            return sb.ToString();
        }

        private static string FormatRS(int errors)
        {
            return errors < 0 ? "FAIL" : errors.ToString(Invariant);
        }

        // ASCII serial from the record's zero-padded bytes.
        public static string SerialOf(ref LogRecord r)
        {
            var length = 0;
            while (length < LogRecord.SerialLength && r.Serial[length] != 0)
            {
                length++;
            }
            var chars = new char[length];
            for (var i = 0; i < length; i++)
            {
                chars[i] = (char)r.Serial[i];
            }
            return new string(chars);
        }
    }
}
