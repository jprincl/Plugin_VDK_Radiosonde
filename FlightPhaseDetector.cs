using System;

namespace SDRSharp.Radiosonde
{
    // An event of the track model for the debug log, recorded under the store's lock and formatted after it.
    public struct TrackEvent
    {
        public const int KindAscent = 0;
        public const int KindBurst = 1;
        public const int KindLanded = 2;
        public const int KindWindLayer = 3;

        public int Kind;
        public double Altitude; // m: where the phase changed; the layer base for KindWindLayer
        public int FrameNumber;
        public double Speed; // m/s, KindWindLayer
        public double Direction; // deg the wind blows from, KindWindLayer
        public int Count; // frames in the layer, KindWindLayer
    }

    // Up to Capacity events per update, preallocated.
    public sealed class TrackEvents
    {
        public const int Capacity = 4;

        private readonly TrackEvent[] _items = new TrackEvent[Capacity];
        private int _count;

        public int Count => _count;

        public TrackEvent this[int index] => _items[index];

        public void Add(TrackEvent item)
        {
            if (_count < Capacity)
            {
                _items[_count] = item;
                _count++;
            }
        }

        public void Clear()
        {
            _count = 0;
        }
    }

    // Flight phase from the climb rate, with hysteresis: a phase changes only after the new behaviour has held for a
    // number of consecutive frames, so one noisy GPS velocity cannot flip it.
    // - Unknown -> Ascent: climb >= RisingClimb for RisingFrames frames.
    // - Ascent (or Unknown) -> Descent (the burst): climb <= FallingClimb for FallingFrames frames and the sonde at
    //   least BurstDrop below its highest point; the burst point is the highest point.
    // - Descent -> Landed: |climb| < StillClimb for StillFrames frames.
    // Also feeds the wind profile during the ascent. Only field arithmetic: it runs under TrackStore.SyncRoot.
    public sealed class FlightPhaseDetector
    {
        public const double RisingClimb = 2.0; // m/s
        public const int RisingFrames = 10;
        public const double FallingClimb = -2.0; // m/s
        public const int FallingFrames = 10;
        public const double BurstDrop = 100.0; // m below the highest point
        public const double StillClimb = 1.0; // m/s
        public const int StillFrames = 30;

        public void Update(SondeTrack track, TrackEvents events)
        {
            var points = track.Points;
            var index = points.Count - 1;
            var point = points[index];
            var climb = point.ClimbRate;

            if (track.MaxAltitudeIndex < 0 || point.Altitude > points[track.MaxAltitudeIndex].Altitude)
            {
                track.MaxAltitudeIndex = index;
            }

            if (double.IsNaN(climb))
            {
                return;
            }

            track.RisingCount = climb >= RisingClimb ? Saturate(track.RisingCount, RisingFrames) : 0;
            track.FallingCount = climb <= FallingClimb ? Saturate(track.FallingCount, FallingFrames) : 0;
            track.StillCount = Math.Abs(climb) < StillClimb ? Saturate(track.StillCount, StillFrames) : 0;

            switch (track.Phase)
            {
                case FlightPhase.Unknown:
                    if (track.RisingCount >= RisingFrames)
                    {
                        SetPhase(track, FlightPhase.Ascent, events, TrackEvent.KindAscent, point);
                    }
                    else
                    {
                        CheckBurst(track, events);
                    }
                    break;

                case FlightPhase.Ascent:
                    track.Wind.Add(point.Altitude, point.Speed, point.Heading, events);
                    CheckBurst(track, events);
                    break;

                case FlightPhase.Descent:
                    if (track.StillCount >= StillFrames)
                    {
                        SetPhase(track, FlightPhase.Landed, events, TrackEvent.KindLanded, point);
                    }
                    break;
            }
        }

        private void CheckBurst(SondeTrack track, TrackEvents events)
        {
            var points = track.Points;
            var maxPoint = points[track.MaxAltitudeIndex];
            if (track.FallingCount >= FallingFrames && points[points.Count - 1].Altitude <= maxPoint.Altitude - BurstDrop)
            {
                track.BurstIndex = track.MaxAltitudeIndex;
                track.Wind.Finish(events);
                SetPhase(track, FlightPhase.Descent, events, TrackEvent.KindBurst, maxPoint);
            }
        }

        private static void SetPhase(SondeTrack track, FlightPhase phase, TrackEvents events, int kind, TrackPoint point)
        {
            track.Phase = phase;
            track.Version = track.Version < int.MaxValue ? track.Version + 1 : 0;
            var item = new TrackEvent();
            item.Kind = kind;
            item.Altitude = point.Altitude;
            item.FrameNumber = point.FrameNumber;
            events.Add(item);
        }

        private static int Saturate(int count, int limit)
        {
            if (count < limit)
            {
                count++;
            }
            return count;
        }
    }

    // Wind by altitude layers from the sonde's horizontal GPS velocity during the ascent (a balloon drifts with the
    // wind): the mean east and north components per layer give the wind speed and the direction it blows from.
    public sealed class WindProfile
    {
        public const double LayerThickness = 250.0; // m
        public const int LayerCount = 200; // up to 50 km

        private readonly double[] _sumEast = new double[LayerCount];
        private readonly double[] _sumNorth = new double[LayerCount];
        private readonly int[] _counts = new int[LayerCount];
        private int _currentLayer = -1;

        public int Version { get; private set; }

        // Mean wind of a layer: speed (m/s) and the direction it blows from (deg); false when the layer has no data.
        public bool Get(int layer, out double speed, out double direction, out int count)
        {
            speed = double.NaN;
            direction = double.NaN;
            count = 0;
            if (layer < 0 || layer >= LayerCount || _counts[layer] == 0)
            {
                return false;
            }
            count = _counts[layer];
            var east = _sumEast[layer] / count;
            var north = _sumNorth[layer] / count;
            speed = Math.Sqrt(east * east + north * north);
            direction = Math.Atan2(-east, -north) * 180.0 / Math.PI;
            if (direction < 0.0)
            {
                direction += 360.0;
            }
            return true;
        }

        public static int LayerOf(double altitude)
        {
            return altitude < 0.0 ? -1 : (int)(altitude / LayerThickness);
        }

        public void Add(double altitude, double speed, double heading, TrackEvents events)
        {
            var layer = LayerOf(altitude);
            if (layer < 0 || layer >= LayerCount || double.IsNaN(speed) || double.IsNaN(heading))
            {
                return;
            }
            if (layer != _currentLayer)
            {
                Finish(events);
                _currentLayer = layer;
            }
            var radians = heading * Math.PI / 180.0;
            _sumEast[layer] += speed * Math.Sin(radians);
            _sumNorth[layer] += speed * Math.Cos(radians);
            if (_counts[layer] < int.MaxValue)
            {
                _counts[layer]++;
            }
        }

        // Closes the current layer: one event with its wind.
        public void Finish(TrackEvents events)
        {
            double speed;
            double direction;
            int count;
            if (_currentLayer >= 0 && Get(_currentLayer, out speed, out direction, out count))
            {
                var item = new TrackEvent();
                item.Kind = TrackEvent.KindWindLayer;
                item.Altitude = _currentLayer * LayerThickness;
                item.Speed = speed;
                item.Direction = direction;
                item.Count = count;
                events.Add(item);
                Version = Version < int.MaxValue ? Version + 1 : 0;
            }
            _currentLayer = -1;
        }
    }
}
