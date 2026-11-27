using System;
using System.Text;

namespace SDRSharp.Radiosonde
{
    // RS41 calibration and configuration data: 51 fragments of 16 bytes, one per frame in the status block, assembled
    // across frames. Field offsets: sondedump sonde/rs41/protocol.h (RS41Calibration), credited there to
    // einergehtnochrein/ra-firmware; cross-checked against rs1729/RS rs41mod.c get_CalData.
    public sealed class Rs41Calibration
    {
        public const int FragmentCount = 51;
        public const int FragmentSize = 16;
        public const int Size = FragmentCount * FragmentSize;

        private const int TemperatureReferenceOffset = 61; // 2 floats, ohm
        private const int HumidityReferenceOffset = 69; // 2 floats, pF
        private const int TemperaturePolynomialOffset = 77; // 3 floats
        private const int TemperatureCoefficientsOffset = 89; // 7 floats
        private const int HumidityCapacitanceOffset = 117; // 2 floats
        private const int HumidityMatrixOffset = 125; // 7 x 6 floats
        private const int HumidityTemperaturePolynomialOffset = 293; // 3 floats
        private const int HumidityTemperatureCoefficientsOffset = 305; // 7 floats
        private const int PressureCoefficientsOffset = 606; // 18 floats
        private const int SubtypeOffset = 0x218; // 8 ASCII bytes in fragment 0x21, a 9th at 0x220 in fragment 0x22
        private const int BurstKillTimerOffset = 0x320; // ushort, s, in fragment 0x32; 0xFFFF = inactive

        private readonly byte[] _data = new byte[Size];
        private readonly bool[] _received = new bool[FragmentCount];
        private readonly byte[] _subtypeBytes = new byte[9];
        private int _receivedCount;
        private string _subtype = "";

        public int ReceivedCount => _receivedCount;

        public bool IsComplete => _receivedCount == FragmentCount;

        public double Percent => _receivedCount * 100.0 / FragmentCount;

        // "RS41-SG", "RS41-SGP", ... once fragment 0x21 (and 0x22) is in; "" before.
        public string Subtype => _subtype;

        public bool HasPressureSensor => _subtype.IndexOf("SGP", StringComparison.Ordinal) >= 0;

        public int BurstKillTimer
        {
            get
            {
                if (!_received[BurstKillTimerOffset / FragmentSize])
                {
                    return -1;
                }
                var value = _data[BurstKillTimerOffset] | (_data[BurstKillTimerOffset + 1] << 8);
                return value == 0xFFFF ? -1 : value;
            }
        }

        public void Clear()
        {
            Array.Clear(_data, 0, Size);
            Array.Clear(_received, 0, FragmentCount);
            Array.Clear(_subtypeBytes, 0, _subtypeBytes.Length);
            _receivedCount = 0;
            _subtype = "";
        }

        // fragment: index 0 .. FragmentCount - 1; data: FragmentSize bytes at offset.
        public void Store(int fragment, byte[] data, int offset)
        {
            if (fragment < 0 || fragment >= FragmentCount)
            {
                return;
            }
            Buffer.BlockCopy(data, offset, _data, fragment * FragmentSize, FragmentSize);
            if (!_received[fragment])
            {
                _received[fragment] = true;
                _receivedCount++;
            }
            if (fragment == SubtypeOffset / FragmentSize || fragment == SubtypeOffset / FragmentSize + 1)
            {
                UpdateSubtype();
            }
        }

        public float TemperatureReference(int index)
        {
            return ReadFloat(TemperatureReferenceOffset + 4 * index);
        }

        public float HumidityReference(int index)
        {
            return ReadFloat(HumidityReferenceOffset + 4 * index);
        }

        public float TemperaturePolynomial(int index)
        {
            return ReadFloat(TemperaturePolynomialOffset + 4 * index);
        }

        public float TemperatureCoefficient(int index)
        {
            return ReadFloat(TemperatureCoefficientsOffset + 4 * index);
        }

        public float HumidityCapacitance(int index)
        {
            return ReadFloat(HumidityCapacitanceOffset + 4 * index);
        }

        public float HumidityMatrix(int row, int column)
        {
            return ReadFloat(HumidityMatrixOffset + 4 * (6 * row + column));
        }

        public float HumidityTemperaturePolynomial(int index)
        {
            return ReadFloat(HumidityTemperaturePolynomialOffset + 4 * index);
        }

        public float HumidityTemperatureCoefficient(int index)
        {
            return ReadFloat(HumidityTemperatureCoefficientsOffset + 4 * index);
        }

        public float PressureCoefficient(int index)
        {
            return ReadFloat(PressureCoefficientsOffset + 4 * index);
        }

        private float ReadFloat(int offset)
        {
            return BitConverter.ToSingle(_data, offset);
        }

        // Builds the string only when the bytes change: no allocation per frame.
        private void UpdateSubtype()
        {
            var changed = false;
            for (var i = 0; i < _subtypeBytes.Length; i++)
            {
                var value = _received[(SubtypeOffset + i) / FragmentSize] ? _data[SubtypeOffset + i] : (byte)0;
                if (value < 0x20 || value >= 0x7F)
                {
                    value = 0;
                }
                if (_subtypeBytes[i] != value)
                {
                    _subtypeBytes[i] = value;
                    changed = true;
                }
            }
            if (changed)
            {
                var length = 0;
                while (length < _subtypeBytes.Length && _subtypeBytes[length] != 0)
                {
                    length++;
                }
                _subtype = Encoding.ASCII.GetString(_subtypeBytes, 0, length);
            }
        }
    }
}
