using SDRSharp.Radio;
using System;
using System.Threading;

namespace SDRSharp.Radiosonde
{
    // What the panel reads: the decoder status after an attempt and the latest decoded frame.
    public sealed class SondeSnapshot
    {
        public long Created { get; set; } // Environment.TickCount64, ms

        public bool HasFrame { get; set; }

        public SondeFrame Frame { get; private set; }

        public DecoderStatus Status { get; private set; }

        public SondeSnapshot()
        {
            Frame = new SondeFrame();
            Status = new DecoderStatus();
        }
    }

    // PreIF hook. Process resamples the tuned channel to WorkRate and writes it to a ring; the decoder worker runs
    // the FM discriminator and the sonde decoder on fixed blocks, logs every attempt through the SondeLogger and
    // publishes a SondeSnapshot to the panel through a result ring.
    public unsafe class SondeProcessor : IIQProcessor, ISondeFrameSink, IDisposable
    {
        public const double WorkRate = 48000.0; // S/s: 10 samples per RS41 bit

        // The channel spans +/-FmDiscriminator.ChannelBandwidth / 2; PreIF is flat to 0.4 x its rate
        // (docs\02-stream-hooks.md 2.4).
        public const double MinSampleRate = FmDiscriminator.ChannelBandwidth / 2.0 / 0.4; // S/s

        private const int BlockLength = 4800; // samples at WorkRate: 100 ms
        private const int SlotCount = 30; // 3 s of input
        private const int SnapshotSlotCount = 4;

        private double _sampleRate;
        private double _workRate = WorkRate;
        private volatile bool _enabled;
        private volatile bool _rebuildNeeded = true;
        private volatile bool _rateTooLow;
        private volatile bool _gapPending;
        private volatile bool _overflowPending;
        private volatile bool _resetPending;
        private volatile string _failure;
        private volatile int _overflows;
        private long _lastInputTime;
        private double _observerLatitude;
        private double _observerLongitude;
        private double _observerAltitude;
        private IQResampler _resampler;
        private UnsafeBuffer _resampleBuffer;
        private double _resampleRatio;
        private ComplexCircularBuffer _ring;
        private Thread _workerThread;
        private UnsafeBuffer _frequencyBuffer;
        private readonly FmDiscriminator _discriminator = new FmDiscriminator();
        private readonly Rs41Decoder _decoder;
        private readonly SondeLogger _logger = new SondeLogger();
        private readonly TrackStore _tracks;
        private readonly TcpJsonSink _tcp = new TcpJsonSink();
        private readonly FrameDispatcher _dispatcher;
        private volatile string _exportFolder = "";

        // Worker thread state.
        private readonly SondeFrame _lastFrame = new SondeFrame();
        private bool _hasFrame;
        private bool _frameInAttempt;
        private LogRecord _record;
        private readonly SondeSnapshot[] _snapshots = new SondeSnapshot[SnapshotSlotCount];
        private int _snapshotSlot;
        private volatile SondeSnapshot _lastSnapshot;

        public SondeProcessor()
        {
            _decoder = new Rs41Decoder(this);
            _tracks = new TrackStore(_logger);
            _dispatcher = new FrameDispatcher(new IRecordSink[] { _tracks, _logger, _tcp });
            for (var i = 0; i < SnapshotSlotCount; i++)
            {
                _snapshots[i] = new SondeSnapshot();
            }
        }

        public double SampleRate
        {
            get { return _sampleRate; }
            set
            {
                Interlocked.Exchange(ref _sampleRate, value);
                _rebuildNeeded = true;
            }
        }

        public bool Enabled
        {
            get { return _enabled; }
            set
            {
                if (value)
                {
                    if (!_enabled)
                    {
                        Start();
                        _enabled = true;
                    }
                }
                else
                {
                    _enabled = false;
                    if (_workerThread != null)
                    {
                        Stop();
                    }
                }
            }
        }

        public bool CsvLog
        {
            get { return _logger.CsvEnabled; }
            set { _logger.CsvEnabled = value; }
        }

        public bool DebugLog
        {
            get { return _logger.DebugEnabled; }
            set { _logger.DebugEnabled = value; }
        }

        public string LogFolder
        {
            get { return _logger.Folder; }
            set { _logger.Folder = value; }
        }

        // The CSV file being written, or null.
        public string CsvPath => _logger.CsvPath;

        public string LogFailure
        {
            get
            {
                var failure = _logger.Failure;
                return failure != null ? failure : _dispatcher.Failure;
            }
        }

        // Default folder of the GPX / KML exports.
        public string ExportFolder
        {
            get { return _exportFolder; }
            set { _exportFolder = value == null ? "" : value; }
        }

        // The flights heard this session (map, exports).
        public TrackStore Tracks => _tracks;

        // TCP JSON-lines output of every decoded frame.
        public TcpJsonSink Tcp => _tcp;

        // deg, WGS84; lat = lon = 0 means no observer.
        public double ObserverLatitude
        {
            get { return Interlocked.CompareExchange(ref _observerLatitude, 0.0, 0.0); }
            set { Interlocked.Exchange(ref _observerLatitude, value); }
        }

        public double ObserverLongitude
        {
            get { return Interlocked.CompareExchange(ref _observerLongitude, 0.0, 0.0); }
            set { Interlocked.Exchange(ref _observerLongitude, value); }
        }

        // m above the WGS84 ellipsoid (the sonde's altitude has the same reference).
        public double ObserverAltitude
        {
            get { return Interlocked.CompareExchange(ref _observerAltitude, 0.0, 0.0); }
            set { Interlocked.Exchange(ref _observerAltitude, value); }
        }

        public string Failure => _failure;

        public bool RateTooLow => _rateTooLow;

        public long LastInputTime => Interlocked.Read(ref _lastInputTime);

        public int Overflows => _overflows;

        // Latest result for the panel; display read (docs\04-streams-threads.md 4.7).
        public SondeSnapshot LastSnapshot => _lastSnapshot;

        // UI thread: the worker forgets the sonde at its next block.
        public void Reset()
        {
            _resetPending = true;
        }

        private void Start()
        {
            if (_workerThread != null)
            {
                Stop();
            }
            _failure = null;
            _gapPending = false;
            _overflowPending = false;
            _rebuildNeeded = true;
            if (_frequencyBuffer == null)
            {
                _frequencyBuffer = UnsafeBuffer.Create(BlockLength, sizeof(float));
            }
            _dispatcher.Start();
            _ring = new ComplexCircularBuffer(BlockLength, SlotCount);
            _workerThread = new Thread(WorkerProc);
            _workerThread.Name = "Radiosonde Decoder";
            _workerThread.Start();
        }

        private void Stop()
        {
            _ring.Close();
            _workerThread.Join();
            _workerThread = null;
            _ring.Dispose();
            _dispatcher.Stop();
        }

        public void Process(Complex* buffer, int length)
        {
            if (_rebuildNeeded)
            {
                _rebuildNeeded = false;
                Rebuild();
            }

            Interlocked.Exchange(ref _lastInputTime, Environment.TickCount64);
            if (_rateTooLow || length <= 0)
            {
                return;
            }

            var outLength = (int)Math.Ceiling((length + 1) * _resampleRatio) + 1;
            if (_resampleBuffer == null || _resampleBuffer.Length < outLength)
            {
                if (_resampleBuffer != null)
                {
                    _resampleBuffer.Dispose();
                }
                _resampleBuffer = UnsafeBuffer.Create(outLength, sizeof(Complex));
            }

            var resamplePtr = (Complex*)_resampleBuffer;
            var count = _resampler.Process(buffer, resamplePtr, length);
            if (count > 0 && !_ring.Write(resamplePtr, count, false))
            {
                _overflowPending = true;
                if (_overflows < int.MaxValue)
                {
                    _overflows++;
                }
            }
        }

        private void Rebuild()
        {
            var sampleRate = _sampleRate;
            _rateTooLow = sampleRate < MinSampleRate;
            if (_rateTooLow)
            {
                return;
            }

            if (_resampler != null)
            {
                _resampler.Dispose();
            }
            _resampler = new IQResampler(sampleRate, WorkRate);
            _resampleRatio = _resampler.ActualSampleRate / sampleRate;
            Interlocked.Exchange(ref _workRate, _resampler.ActualSampleRate);
            _gapPending = true;
        }

        private void WorkerProc()
        {
            var ring = _ring;
            var frequencyPtr = (float*)_frequencyBuffer;

            while (true)
            {
                var block = ring.Acquire();
                if (block == null)
                {
                    return;
                }

                try
                {
                    if (_resetPending)
                    {
                        _resetPending = false;
                        _decoder.Clear();
                        _lastFrame.Clear();
                        _hasFrame = false;
                        LogEvent(LogRecord.KindReset, 0.0);
                        Publish(null);
                    }
                    if (_gapPending)
                    {
                        _gapPending = false;
                        _overflowPending = false;
                        var rate = Interlocked.CompareExchange(ref _workRate, 0.0, 0.0);
                        _discriminator.Configure(rate);
                        _decoder.Configure(rate);
                        LogEvent(LogRecord.KindRestart, rate);
                    }
                    if (_overflowPending)
                    {
                        // The blocks queued before the overflow precede the gap; a frame that spans it fails its
                        // Reed-Solomon and block CRC checks.
                        _overflowPending = false;
                        _decoder.Restart();
                        LogEvent(LogRecord.KindOverflow, 0.0);
                    }

                    _discriminator.Process(block, frequencyPtr, BlockLength);
                    _decoder.Process(frequencyPtr, BlockLength);
                }
                catch (Exception ex)
                {
                    _failure = ex.Message;
                    _enabled = false;
                    return;
                }

                ring.Release();
            }
        }

        // Decoder worker thread.
        public void FrameDecoded(SondeFrame frame)
        {
            _lastFrame.CopyFrom(frame);

            var observerLatitude = ObserverLatitude;
            var observerLongitude = ObserverLongitude;
            if ((observerLatitude != 0.0 || observerLongitude != 0.0) && !double.IsNaN(frame.Latitude))
            {
                double azimuth;
                double elevation;
                double range;
                Geodesy.LookAngles(frame.Latitude, frame.Longitude, frame.Altitude, observerLatitude, observerLongitude, ObserverAltitude, out azimuth, out elevation, out range);
                _lastFrame.Azimuth = azimuth;
                _lastFrame.Elevation = elevation;
                _lastFrame.Range = range;
            }

            _hasFrame = true;
            _frameInAttempt = true;
        }

        // Decoder worker thread: after every frame attempt.
        public void FrameAttempted(DecoderStatus status)
        {
            _record.Kind = LogRecord.KindAttempt;
            _record.ReceivedUtcTicks = DateTime.UtcNow.Ticks;
            _record.SyncErrors = status.SyncErrors;
            _record.Inverted = status.Inverted ? 1 : 0;
            _record.Extended = status.Extended ? 1 : 0;
            _record.RSErrors0 = status.RSErrors0;
            _record.RSErrors1 = status.RSErrors1;
            _record.FrameOk = status.FrameOk ? 1 : 0;
            _record.BlockCount = status.BlockCount;
            for (var i = 0; i < DecoderStatus.MaxBlocks; i++)
            {
                _record.BlockTypes[i] = status.BlockTypes[i];
                _record.BlockLengths[i] = status.BlockLengths[i];
                _record.BlockCrcOk[i] = status.BlockCrcOk[i];
            }
            _record.FrequencyOffset = status.FrequencyOffset;
            _record.HasFrame = _frameInAttempt ? 1 : 0;
            if (_frameInAttempt)
            {
                var frame = _lastFrame;
                var serial = frame.Serial;
                for (var i = 0; i < LogRecord.SerialLength; i++)
                {
                    _record.Serial[i] = i < serial.Length ? (byte)serial[i] : (byte)0;
                }
                _record.FrameNumber = frame.FrameNumber;
                _record.TimeUtcTicks = frame.TimeUtcTicks;
                _record.Latitude = frame.Latitude;
                _record.Longitude = frame.Longitude;
                _record.Altitude = frame.Altitude;
                _record.ClimbRate = frame.ClimbRate;
                _record.Speed = frame.Speed;
                _record.Heading = frame.Heading;
                _record.Temperature = frame.Temperature;
                _record.Humidity = frame.Humidity;
                _record.Pressure = frame.Pressure;
                _record.PressureEstimated = frame.PressureEstimated ? 1 : 0;
                _record.Satellites = frame.Satellites;
                _record.BatteryVoltage = frame.BatteryVoltage;
            }
            _frameInAttempt = false;
            _dispatcher.Write(ref _record);

            Publish(status);
        }

        // Worker thread. status null: an empty status (after a reset).
        private void Publish(DecoderStatus status)
        {
            var snapshot = _snapshots[_snapshotSlot];
            if (status != null)
            {
                snapshot.Status.CopyFrom(status);
            }
            else
            {
                snapshot.Status.Clear();
            }
            snapshot.Frame.CopyFrom(_lastFrame);
            snapshot.HasFrame = _hasFrame;
            snapshot.Created = Environment.TickCount64;
            _lastSnapshot = snapshot;
            if (_snapshotSlot < SnapshotSlotCount - 1)
            {
                _snapshotSlot++;
            }
            else
            {
                _snapshotSlot = 0;
            }
        }

        private void LogEvent(int kind, double sampleRate)
        {
            _record.Kind = kind;
            _record.ReceivedUtcTicks = DateTime.UtcNow.Ticks;
            _record.SampleRate = sampleRate;
            _record.HasFrame = 0;
            _dispatcher.Write(ref _record);
        }

        public void Dispose()
        {
            Enabled = false;
            if (_resampler != null)
            {
                _resampler.Dispose();
                _resampler = null;
            }
            if (_resampleBuffer != null)
            {
                _resampleBuffer.Dispose();
                _resampleBuffer = null;
            }
            if (_frequencyBuffer != null)
            {
                _frequencyBuffer.Dispose();
                _frequencyBuffer = null;
            }
            _discriminator.Dispose();
            _decoder.Dispose();
        }
    }
}
