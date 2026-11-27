using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace SDRSharp.Radiosonde
{
    // Sends one JSON object per decoded frame, one per line (JSON Lines), to a TCP server. The dispatcher only queues
    // the line; a sender thread connects, writes and reconnects. While there is no connection the queue keeps the
    // newest MaxQueued lines and drops older ones, so the dispatcher never waits on the network.
    public sealed class TcpJsonSink : IRecordSink
    {
        private const int MaxQueued = 120; // lines: 2 minutes at 1 frame/s
        private const int ConnectTimeout = 3000; // ms
        private const int RetryDelay = 5000; // ms between connection attempts

        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

        private readonly object _queueLock = new object();
        private readonly Queue<string> _queue = new Queue<string>();
        private volatile bool _enabled;
        private volatile string _host = "localhost";
        private volatile int _port = 50000;
        private volatile int _settingsVersion;
        private volatile string _status = "Off";
        private volatile bool _stopping;
        private Thread _thread;

        public bool Enabled
        {
            get { return _enabled; }
            set
            {
                _enabled = value;
                SettingsChanged();
            }
        }

        public string Host
        {
            get { return _host; }
            set
            {
                _host = value == null ? "" : value.Trim();
                SettingsChanged();
            }
        }

        public int Port
        {
            get { return _port; }
            set
            {
                _port = Math.Min(Math.Max(value, 1), 65535);
                SettingsChanged();
            }
        }

        // What the sender is doing, for the panel.
        public string Status => _status;

        private void SettingsChanged()
        {
            var version = _settingsVersion;
            _settingsVersion = version < int.MaxValue ? version + 1 : 0;
            lock (_queueLock)
            {
                Monitor.PulseAll(_queueLock);
            }
        }

        // Dispatcher thread.
        public void Handle(ref LogRecord record)
        {
            if (!_enabled || record.Kind != LogRecord.KindAttempt || record.HasFrame == 0)
            {
                return;
            }
            if (_thread == null)
            {
                _stopping = false;
                _thread = new Thread(SenderProc);
                _thread.Name = "Radiosonde TCP Output";
                _thread.IsBackground = true;
                _thread.Start();
            }

            var line = Format(ref record);
            lock (_queueLock)
            {
                if (_queue.Count >= MaxQueued)
                {
                    _queue.Dequeue();
                }
                _queue.Enqueue(line);
                Monitor.PulseAll(_queueLock);
            }
        }

        // Dispatcher thread, at its end.
        public void Stop()
        {
            if (_thread == null)
            {
                return;
            }
            _stopping = true;
            lock (_queueLock)
            {
                Monitor.PulseAll(_queueLock);
            }
            _thread.Join();
            _thread = null;
            lock (_queueLock)
            {
                _queue.Clear();
            }
            _status = "Off";
        }

        private void SenderProc()
        {
            TcpClient client = null;
            Stream stream = null;
            var connectedVersion = -1;
            var nextAttempt = 0L;
            var buffer = new List<string>();

            try
            {
                while (!_stopping)
                {
                    var version = _settingsVersion;
                    if (client != null && (!_enabled || version != connectedVersion))
                    {
                        client.Dispose();
                        client = null;
                        stream = null;
                    }

                    if (!_enabled)
                    {
                        _status = "Off";
                        WaitForWork(-1);
                        continue;
                    }

                    if (client == null)
                    {
                        var wait = nextAttempt - Environment.TickCount64;
                        if (wait > 0 && version == connectedVersion)
                        {
                            WaitForWork((int)Math.Min(wait, RetryDelay));
                            continue;
                        }
                        connectedVersion = version;
                        var host = _host;
                        var port = _port;
                        _status = "Connecting to " + host + ":" + port.ToString(Invariant);
                        client = Connect(host, port);
                        if (client == null)
                        {
                            nextAttempt = Environment.TickCount64 + RetryDelay;
                            continue;
                        }
                        stream = client.GetStream();
                        _status = "Connected to " + host + ":" + port.ToString(Invariant);
                    }

                    buffer.Clear();
                    lock (_queueLock)
                    {
                        while (_queue.Count > 0)
                        {
                            buffer.Add(_queue.Dequeue());
                        }
                        if (buffer.Count == 0 && !_stopping && _settingsVersion == connectedVersion)
                        {
                            Monitor.Wait(_queueLock);
                        }
                    }

                    try
                    {
                        for (var i = 0; i < buffer.Count; i++)
                        {
                            var bytes = Encoding.UTF8.GetBytes(buffer[i] + "\n");
                            stream.Write(bytes, 0, bytes.Length);
                        }
                    }
                    catch (Exception ex)
                    {
                        // The server went away: reconnect after RetryDelay; the lines being written are lost.
                        _status = "Disconnected: " + ex.Message;
                        client.Dispose();
                        client = null;
                        stream = null;
                        nextAttempt = Environment.TickCount64 + RetryDelay;
                    }
                }
            }
            finally
            {
                if (client != null)
                {
                    client.Dispose();
                }
            }
        }

        private TcpClient Connect(string host, int port)
        {
            var client = new TcpClient();
            try
            {
                var task = client.ConnectAsync(host, port);
                if (task.Wait(ConnectTimeout) && client.Connected)
                {
                    return client;
                }
                _status = "No connection to " + host + ":" + port.ToString(Invariant) + " (timeout), retrying";
            }
            catch (Exception ex)
            {
                var inner = ex is AggregateException && ex.InnerException != null ? ex.InnerException : ex;
                _status = "No connection to " + host + ":" + port.ToString(Invariant) + ": " + inner.Message + ", retrying";
            }
            client.Dispose();
            return null;
        }

        // Waits for a queued line, a settings change or the stop, at most timeout ms (-1 = no limit).
        private void WaitForWork(int timeout)
        {
            lock (_queueLock)
            {
                if (!_stopping)
                {
                    Monitor.Wait(_queueLock, timeout);
                }
            }
        }

        private static string Format(ref LogRecord r)
        {
            var sb = new StringBuilder(320);
            sb.Append("{\"serial\":\"").Append(SondeLogger.SerialOf(ref r)).Append('"');
            sb.Append(",\"frame\":").Append(r.FrameNumber.ToString(Invariant));
            sb.Append(",\"time\":");
            if (r.TimeUtcTicks != 0)
            {
                sb.Append('"').Append(new DateTime(r.TimeUtcTicks, DateTimeKind.Utc).ToString("yyyy-MM-ddTHH:mm:ssZ", Invariant)).Append('"');
            }
            else
            {
                sb.Append("null");
            }
            AppendNumber(sb, "lat", r.Latitude, "0.000000");
            AppendNumber(sb, "lon", r.Longitude, "0.000000");
            AppendNumber(sb, "alt", r.Altitude, "0.0");
            AppendNumber(sb, "climb", r.ClimbRate, "0.0");
            AppendNumber(sb, "speed", r.Speed, "0.0");
            AppendNumber(sb, "heading", r.Heading, "0.0");
            AppendNumber(sb, "temp", r.Temperature, "0.0");
            AppendNumber(sb, "humidity", r.Humidity, "0.0");
            AppendNumber(sb, "pressure", r.Pressure, "0.0");
            sb.Append(",\"pressure_estimated\":").Append(r.PressureEstimated != 0 ? "true" : "false");
            sb.Append(",\"sats\":").Append(r.Satellites >= 0 ? r.Satellites.ToString(Invariant) : "null");
            AppendNumber(sb, "battery", r.BatteryVoltage, "0.0");
            sb.Append('}');
            return sb.ToString();
        }

        private static void AppendNumber(StringBuilder sb, string name, double value, string format)
        {
            sb.Append(",\"").Append(name).Append("\":");
            sb.Append(double.IsNaN(value) ? "null" : value.ToString(format, Invariant));
        }
    }
}
