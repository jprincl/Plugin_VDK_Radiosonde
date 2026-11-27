using SDRSharp.Radio;
using System;
using System.Numerics;

namespace SDRSharp.Radiosonde
{
    // Vaisala RS41: 4800 Bd binary GFSK, one frame per second. Frame layout (bytes, after de-whitening):
    // 0..7 sync header, 8..55 Reed-Solomon parity (2 x 24), 56 frame type, 57.. blocks; 320 bytes standard, 518
    // extended. Bytes are sent least significant bit first and whitened by XOR with a 64-byte sequence from byte 0.
    // Reed-Solomon RS(255, 231) over GF(256), polynomial 0x11D, first root 0, two codewords interleaved byte by byte
    // from byte 56. Sources: sondedump sonde/rs41/protocol.h and frame.c; rs1729/RS rs41mod.c (header bytes).
    // Worker thread only.
    public unsafe sealed class Rs41Decoder : ISondeDecoder, IDisposable
    {
        public const double SymbolRate = 4800.0; // Bd

        private const ulong SyncWord = 0x086D53884469481F; // on-air bits of the header, first bit in the MSB
        private const int SyncLength = 64; // bits
        private const int MaxSyncErrors = 8; // bits; false sync on noise: C(64, <=8) / 2^64 = 2.5e-10 per bit position
        private const int HeaderLength = 8; // bytes
        private const int ParityOffset = 8;
        private const int ParityLength = 24; // bytes per codeword
        private const int TypeOffset = 56;
        private const int StandardLength = 320; // bytes
        private const int ExtendedLength = 518; // bytes
        private const byte StandardType = 0x0F;
        private const byte ExtendedType = 0xF0;
        private const int Codewords = 2;
        private const int DataSymbols = 231; // RS(255, 231)
        private const int FieldPolynomial = 0x11D;

        // The header after de-whitening (rs41mod.c rs41_header_bytes).
        private static readonly byte[] Header = new byte[] { 0x86, 0x35, 0xF4, 0x40, 0x93, 0xDF, 0x1A, 0x60 };

        // Whitening sequence, XORed onto byte i with Whitening[i % 64] (sondedump frame.c _prn).
        private static readonly byte[] Whitening = new byte[]
        {
            0x96, 0x83, 0x3E, 0x51, 0xB1, 0x49, 0x08, 0x98,
            0x32, 0x05, 0x59, 0x0E, 0xF9, 0x44, 0xC6, 0x26,
            0x21, 0x60, 0xC2, 0xEA, 0x79, 0x5D, 0x6D, 0xA1,
            0x54, 0x69, 0x47, 0x0C, 0xDC, 0xE8, 0x5C, 0xF1,
            0xF7, 0x76, 0x82, 0x7F, 0x07, 0x99, 0xA2, 0x2C,
            0x93, 0x7C, 0x30, 0x63, 0xF5, 0x10, 0x2E, 0x61,
            0xD0, 0xBC, 0xB4, 0xB6, 0x06, 0xAA, 0xF4, 0x23,
            0x78, 0x6E, 0x3B, 0xAE, 0xBF, 0x7B, 0x4C, 0xC1
        };

        private readonly ISondeFrameSink _sink;
        private readonly BitSlicer _slicer = new BitSlicer();
        private readonly ReedSolomon _reedSolomon = new ReedSolomon(DataSymbols, FieldPolynomial, 0);
        private readonly Rs41Parser _parser = new Rs41Parser();
        private readonly DecoderStatus _status = new DecoderStatus();
        private readonly SondeFrame _frame = new SondeFrame();
        private readonly byte[] _data = new byte[ExtendedLength];
        private readonly byte[] _codeword = new byte[ReedSolomon.N];
        private UnsafeBuffer _bits;

        private bool _reading;
        private ulong _shift;
        private int _shiftCount;
        private bool _inverted;
        private int _syncErrors;
        private int _byteIndex;
        private int _bitIndex;
        private int _currentByte;
        private int _frameLength;

        public Rs41Decoder(ISondeFrameSink sink)
        {
            _sink = sink;
        }

        public string Model => "RS41";

        public void Configure(double sampleRate)
        {
            _slicer.Configure(sampleRate, SymbolRate);
            Restart();
        }

        public void Restart()
        {
            _slicer.Reset();
            _reading = false;
            _shift = 0;
            _shiftCount = 0;
        }

        public void Clear()
        {
            Restart();
            _parser.Clear();
            _status.Clear();
            _frame.Clear();
        }

        public void Process(float* frequency, int length)
        {
            if (_bits == null || _bits.Length < length)
            {
                if (_bits != null)
                {
                    _bits.Dispose();
                }
                _bits = UnsafeBuffer.Create(length, sizeof(byte));
            }

            var bitsPtr = (byte*)_bits;
            var count = _slicer.Process(frequency, length, bitsPtr);
            for (var i = 0; i < count; i++)
            {
                if (_reading)
                {
                    ReadBit(bitsPtr[i]);
                }
                else
                {
                    HuntSync(bitsPtr[i]);
                }
            }
        }

        private void HuntSync(int bit)
        {
            _shift = (_shift << 1) | (uint)bit;
            if (_shiftCount < SyncLength)
            {
                _shiftCount++;
            }
            if (_shiftCount < SyncLength)
            {
                return;
            }

            var distance = BitOperations.PopCount(_shift ^ SyncWord);
            if (distance <= MaxSyncErrors)
            {
                StartFrame(false, distance);
            }
            else if (SyncLength - distance <= MaxSyncErrors)
            {
                StartFrame(true, SyncLength - distance);
            }
        }

        private void StartFrame(bool inverted, int syncErrors)
        {
            _reading = true;
            _inverted = inverted;
            _syncErrors = syncErrors;
            Buffer.BlockCopy(Header, 0, _data, 0, HeaderLength);
            _byteIndex = HeaderLength;
            _bitIndex = 0;
            _currentByte = 0;
            _frameLength = ExtendedLength;
        }

        private void ReadBit(int bit)
        {
            if (_inverted)
            {
                bit ^= 1;
            }
            _currentByte |= bit << _bitIndex;
            if (_bitIndex < 7)
            {
                _bitIndex++;
                return;
            }

            _data[_byteIndex] = (byte)(_currentByte ^ Whitening[_byteIndex % Whitening.Length]);
            _bitIndex = 0;
            _currentByte = 0;

            if (_byteIndex == TypeOffset)
            {
                // The type byte is decided by the nearer of its two values (it is in codeword 1, corrected later).
                var type = _data[TypeOffset];
                var extended = BitOperations.PopCount((uint)(type ^ ExtendedType)) < BitOperations.PopCount((uint)(type ^ StandardType));
                _frameLength = extended ? ExtendedLength : StandardLength;
            }

            if (_byteIndex < _frameLength - 1)
            {
                _byteIndex++;
            }
            else
            {
                ProcessFrame();
                _reading = false;
                _shift = 0;
                _shiftCount = 0;
            }
        }

        private void ProcessFrame()
        {
            var extended = _frameLength == ExtendedLength;
            var dataLength = extended ? DataSymbols : (StandardLength - TypeOffset) / Codewords;

            var errors0 = CorrectCodeword(0, dataLength);
            var errors1 = CorrectCodeword(1, dataLength);
            var frameOk = errors0 >= 0 && errors1 >= 0;

            var status = _status;
            status.SyncErrors = _syncErrors;
            status.Inverted = _inverted;
            status.Extended = extended;
            status.RSErrors0 = errors0;
            status.RSErrors1 = errors1;
            status.FrameOk = frameOk;
            if (frameOk)
            {
                if (status.GoodFrames < int.MaxValue)
                {
                    status.GoodFrames++;
                }
                var corrections = errors0 + errors1;
                if (status.TotalCorrections <= int.MaxValue - corrections)
                {
                    status.TotalCorrections += corrections;
                }
            }
            else
            {
                if (status.BadFrames < int.MaxValue)
                {
                    status.BadFrames++;
                }
            }

            var statusOk = _parser.Parse(_data, _frameLength, status, _frame);
            status.FrequencyOffset = _slicer.Offset;
            status.Created = Environment.TickCount64;

            if (statusOk)
            {
                _frame.Created = status.Created;
                _sink.FrameDecoded(_frame);
            }
            _sink.FrameAttempted(status);
        }

        // Codeword c holds data bytes TypeOffset + 2 i + c (i < dataLength; zeros up to DataSymbols for a standard
        // frame) and parity bytes ParityOffset + 24 c + j. Corrects the frame in place; returns the bytes corrected or -1.
        private int CorrectCodeword(int codeword, int dataLength)
        {
            var block = _codeword;
            for (var i = 0; i < dataLength; i++)
            {
                block[i] = _data[TypeOffset + Codewords * i + codeword];
            }
            for (var i = dataLength; i < DataSymbols; i++)
            {
                block[i] = 0;
            }
            for (var j = 0; j < ParityLength; j++)
            {
                block[DataSymbols + j] = _data[ParityOffset + ParityLength * codeword + j];
            }

            var errors = _reedSolomon.Decode(block, dataLength);
            if (errors > 0)
            {
                for (var i = 0; i < dataLength; i++)
                {
                    _data[TypeOffset + Codewords * i + codeword] = block[i];
                }
                for (var j = 0; j < ParityLength; j++)
                {
                    _data[ParityOffset + ParityLength * codeword + j] = block[DataSymbols + j];
                }
            }
            return errors;
        }

        public void Dispose()
        {
            if (_bits != null)
            {
                _bits.Dispose();
                _bits = null;
            }
        }
    }
}
