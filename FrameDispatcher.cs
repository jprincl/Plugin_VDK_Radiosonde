using SDRSharp.Radio;
using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace SDRSharp.Radiosonde
{
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct LogRecord
    {
        public const int KindAttempt = 0;
        public const int KindRestart = 1; // the decoder restarted: input gap or new rate
        public const int KindReset = 2; // the user reset the decoder
        public const int KindOverflow = 3; // the input ring was full: samples lost
        public const int SerialLength = 8;

        public int Kind;
        public long ReceivedUtcTicks; // DateTime ticks, UTC, when the record was made
        public double SampleRate; // S/s, KindRestart
        public int SyncErrors;
        public int Inverted;
        public int Extended;
        public int RSErrors0;
        public int RSErrors1;
        public int FrameOk;
        public int BlockCount;
        public fixed byte BlockTypes[DecoderStatus.MaxBlocks];
        public fixed byte BlockLengths[DecoderStatus.MaxBlocks];
        public fixed byte BlockCrcOk[DecoderStatus.MaxBlocks];
        public double FrequencyOffset; // Hz
        public int HasFrame; // the attempt decoded the status block: the frame fields below are valid
        public fixed byte Serial[SerialLength]; // ASCII, zero-padded
        public int FrameNumber;
        public long TimeUtcTicks; // 0 = no GPS time
        public double Latitude;
        public double Longitude;
        public double Altitude;
        public double ClimbRate;
        public double Speed;
        public double Heading;
        public double Temperature;
        public double Humidity;
        public double Pressure;
        public int PressureEstimated;
        public int Satellites;
        public double BatteryVoltage;
    }

    // A consumer of the decoder's records, called on the dispatcher thread in the order the records were made.
    public interface IRecordSink
    {
        void Handle(ref LogRecord record);

        // The dispatcher thread is ending (disable, exit): release files and connections.
        void Stop();
    }

    // Carries every record from the decoder worker to the sinks (CSV / debug log, track store, TCP output) on its own
    // thread, through a byte FIFO: the decoder worker only copies the record; formatting, files, sockets and the
    // track model run here. Lives while the processor is enabled.
    public unsafe sealed class FrameDispatcher
    {
        private readonly IRecordSink[] _sinks;
        private readonly byte[] _record = new byte[sizeof(LogRecord)];
        private FifoStream _fifo;
        private Thread _thread;
        private volatile string _failure;

        // The last exception a sink threw, or null.
        public string Failure => _failure;

        public FrameDispatcher(IRecordSink[] sinks)
        {
            _sinks = sinks;
        }

        // UI thread, at the enable.
        public void Start()
        {
            _fifo = new FifoStream(BlockMode.BlockingRead);
            _thread = new Thread(ThreadProc);
            _thread.Name = "Radiosonde Dispatcher";
            _thread.Start();
        }

        // UI thread, after the decoder worker has stopped writing.
        public void Stop()
        {
            if (_thread == null)
            {
                return;
            }
            _fifo.Close();
            _thread.Join();
            _thread = null;
            _fifo.Dispose();
        }

        // Decoder worker thread.
        public void Write(ref LogRecord record)
        {
            fixed (LogRecord* recordPtr = &record)
            {
                _fifo.Write((byte*)recordPtr, sizeof(LogRecord));
            }
        }

        private void ThreadProc()
        {
            var fifo = _fifo;
            try
            {
                fixed (byte* recordPtr = _record)
                {
                    while (true)
                    {
                        var filled = 0;
                        while (filled < sizeof(LogRecord))
                        {
                            var read = fifo.Read(recordPtr + filled, sizeof(LogRecord) - filled);
                            if (read <= 0)
                            {
                                return;
                            }
                            filled += read;
                        }
                        for (var i = 0; i < _sinks.Length; i++)
                        {
                            try
                            {
                                _sinks[i].Handle(ref *(LogRecord*)recordPtr);
                            }
                            catch (Exception ex)
                            {
                                // A sink that fails on one record loses that record only; the others still get it.
                                _failure = _sinks[i].GetType().Name + ": " + ex.Message;
                            }
                        }
                    }
                }
            }
            finally
            {
                for (var i = 0; i < _sinks.Length; i++)
                {
                    _sinks[i].Stop();
                }
            }
        }
    }
}
