namespace SDRSharp.Radiosonde
{
    // The decoder's state after its latest frame attempt: what the sync, the error correction and the block checks
    // found, and the counts since the last reset (saturating at int.MaxValue).
    public sealed class DecoderStatus
    {
        public const int MaxBlocks = 16;

        public long Created { get; set; } // Environment.TickCount64 of the latest attempt, ms; 0 = none yet

        public int SyncErrors { get; set; } // bits of the sync word received wrong

        public bool Inverted { get; set; } // the sync word was found with inverted bits

        public bool Extended { get; set; } // extended frame (with XDATA room)

        public int RSErrors0 { get; set; } // bytes corrected in Reed-Solomon codeword 1; -1 = uncorrectable

        public int RSErrors1 { get; set; } // same for codeword 2

        public bool FrameOk { get; set; } // both codewords decoded

        public int BlockCount { get; set; } // blocks found in the frame, at most MaxBlocks are listed below

        public byte[] BlockTypes { get; private set; }

        public byte[] BlockLengths { get; private set; } // bytes of payload

        public byte[] BlockCrcOk { get; private set; } // 1 = CRC good

        public double FrequencyOffset { get; set; } // Hz, signal centre relative to the tuned frequency

        public int GoodFrames { get; set; }

        public int BadFrames { get; set; }

        public int TotalCorrections { get; set; } // bytes corrected by Reed-Solomon

        public int CrcErrors { get; set; } // blocks that failed their CRC

        public DecoderStatus()
        {
            BlockTypes = new byte[MaxBlocks];
            BlockLengths = new byte[MaxBlocks];
            BlockCrcOk = new byte[MaxBlocks];
            Clear();
        }

        public void Clear()
        {
            Created = 0;
            SyncErrors = 0;
            Inverted = false;
            Extended = false;
            RSErrors0 = 0;
            RSErrors1 = 0;
            FrameOk = false;
            BlockCount = 0;
            FrequencyOffset = 0.0;
            GoodFrames = 0;
            BadFrames = 0;
            TotalCorrections = 0;
            CrcErrors = 0;
        }

        public void CopyFrom(DecoderStatus source)
        {
            Created = source.Created;
            SyncErrors = source.SyncErrors;
            Inverted = source.Inverted;
            Extended = source.Extended;
            RSErrors0 = source.RSErrors0;
            RSErrors1 = source.RSErrors1;
            FrameOk = source.FrameOk;
            BlockCount = source.BlockCount;
            for (var i = 0; i < MaxBlocks; i++)
            {
                BlockTypes[i] = source.BlockTypes[i];
                BlockLengths[i] = source.BlockLengths[i];
                BlockCrcOk[i] = source.BlockCrcOk[i];
            }
            FrequencyOffset = source.FrequencyOffset;
            GoodFrames = source.GoodFrames;
            BadFrames = source.BadFrames;
            TotalCorrections = source.TotalCorrections;
            CrcErrors = source.CrcErrors;
        }
    }
}
