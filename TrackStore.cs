using System;
using System.Collections.Generic;

namespace SDRSharp.Radiosonde
{
    public enum FlightPhase
    {
        Unknown, // not yet seen climbing or falling steadily
        Ascent,
        Descent, // after the burst
        Landed
    }

    // One received position with the telemetry of its frame. Immutable once added to a track.
    public sealed class TrackPoint
    {
        public long TimeUtcTicks { get; set; } // GPS time; 0 = none
        public long ReceivedUtcTicks { get; set; }
        public int FrameNumber { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double Altitude { get; set; } // m, WGS84 ellipsoid
        public double ClimbRate { get; set; } // m/s
        public double Speed { get; set; } // m/s
        public double Heading { get; set; } // deg
        public double Temperature { get; set; } // deg C
        public double Humidity { get; set; } // %
        public double Pressure { get; set; } // hPa
        public bool PressureEstimated { get; set; }
        public int Satellites { get; set; }
        public double BatteryVoltage { get; set; } // V
    }

    // The flight of one sonde. Written on the dispatcher thread, read by the UI under TrackStore.SyncRoot.
    public sealed class SondeTrack
    {
        public SondeTrack(string serial)
        {
            Serial = serial;
            Points = new List<TrackPoint>();
            Wind = new WindProfile();
            Phase = FlightPhase.Unknown;
            BurstIndex = -1;
            MaxAltitudeIndex = -1;
        }

        public string Serial { get; private set; }

        public List<TrackPoint> Points { get; private set; } // the launch point is Points[0]: the first valid position

        public FlightPhase Phase { get; set; }

        public int BurstIndex { get; set; } // index of the highest point once the burst is detected; -1 before

        public int MaxAltitudeIndex { get; set; }

        public WindProfile Wind { get; private set; }

        public int Version { get; set; } // changes with the phase, the burst or the wind profile (not with new points)

        // Phase detector counters (FlightPhaseDetector), saturating.
        public int RisingCount { get; set; }
        public int FallingCount { get; set; }
        public int StillCount { get; set; }

        public TrackPoint Last => Points.Count > 0 ? Points[Points.Count - 1] : null;
    }

    // All tracks of the session, by serial, kept in memory until the user clears them or SDR# exits. Fed by the
    // dispatcher (IRecordSink); the map and the exports read it on the UI thread under SyncRoot, copying what they
    // need before any slow work.
    public sealed class TrackStore : IRecordSink
    {
        private readonly object _syncRoot = new object();
        private readonly List<SondeTrack> _tracks = new List<SondeTrack>();
        private readonly Dictionary<string, SondeTrack> _bySerial = new Dictionary<string, SondeTrack>();
        private readonly FlightPhaseDetector _detector = new FlightPhaseDetector();
        private readonly SondeLogger _logger;
        private readonly TrackEvents _events = new TrackEvents();
        private string _activeSerial = "";
        private int _generation;

        public TrackStore(SondeLogger logger)
        {
            _logger = logger;
        }

        public object SyncRoot => _syncRoot;

        // Read under SyncRoot.
        public List<SondeTrack> Tracks => _tracks;

        // Serial of the sonde heard last; read under SyncRoot.
        public string ActiveSerial => _activeSerial;

        // Changes when the tracks are cleared; read under SyncRoot.
        public int Generation => _generation;

        // UI thread.
        public void Clear()
        {
            lock (_syncRoot)
            {
                _tracks.Clear();
                _bySerial.Clear();
                _activeSerial = "";
                _generation = _generation < int.MaxValue ? _generation + 1 : 0;
            }
        }

        // Returns the track of a serial, or of the active sonde when serial is null; null if none. UI thread, under SyncRoot.
        public SondeTrack Find(string serial)
        {
            SondeTrack track;
            if (_bySerial.TryGetValue(serial == null ? _activeSerial : serial, out track))
            {
                return track;
            }
            return null;
        }

        public unsafe void Handle(ref LogRecord record)
        {
            if (record.Kind != LogRecord.KindAttempt || record.HasFrame == 0 || double.IsNaN(record.Latitude) || double.IsNaN(record.Altitude))
            {
                return;
            }
            var serial = SondeLogger.SerialOf(ref record);
            if (serial.Length == 0)
            {
                return;
            }

            var point = new TrackPoint();
            point.TimeUtcTicks = record.TimeUtcTicks;
            point.ReceivedUtcTicks = record.ReceivedUtcTicks;
            point.FrameNumber = record.FrameNumber;
            point.Latitude = record.Latitude;
            point.Longitude = record.Longitude;
            point.Altitude = record.Altitude;
            point.ClimbRate = record.ClimbRate;
            point.Speed = record.Speed;
            point.Heading = record.Heading;
            point.Temperature = record.Temperature;
            point.Humidity = record.Humidity;
            point.Pressure = record.Pressure;
            point.PressureEstimated = record.PressureEstimated != 0;
            point.Satellites = record.Satellites;
            point.BatteryVoltage = record.BatteryVoltage;

            lock (_syncRoot)
            {
                SondeTrack track;
                if (!_bySerial.TryGetValue(serial, out track))
                {
                    track = new SondeTrack(serial);
                    _bySerial.Add(serial, track);
                    _tracks.Add(track);
                }
                track.Points.Add(point);
                _activeSerial = serial;
                _detector.Update(track, _events);
            }

            // The detector's events are formatted and logged after the lock: no allocation or I/O under it.
            for (var i = 0; i < _events.Count; i++)
            {
                _logger.Note(serial + ": " + Format(_events[i]));
            }
            _events.Clear();
        }

        private static string Format(TrackEvent e)
        {
            var invariant = System.Globalization.CultureInfo.InvariantCulture;
            switch (e.Kind)
            {
                case TrackEvent.KindAscent:
                    return "ascent detected at " + e.Altitude.ToString("0", invariant) + " m";

                case TrackEvent.KindBurst:
                    return "burst at " + e.Altitude.ToString("0", invariant) + " m (frame #" + e.FrameNumber.ToString(invariant) + ")";

                case TrackEvent.KindLanded:
                    return "landed at " + e.Altitude.ToString("0", invariant) + " m";

                default:
                    return "wind " + e.Altitude.ToString("0", invariant) + "-" + (e.Altitude + WindProfile.LayerThickness).ToString("0", invariant)
                        + " m: " + e.Speed.ToString("0.0", invariant) + " m/s from " + e.Direction.ToString("0", invariant) + " deg (" + e.Count.ToString(invariant) + " frames)";
            }
        }

        public void Stop()
        {
        }
    }
}
