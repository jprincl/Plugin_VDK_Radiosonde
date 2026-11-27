namespace SDRSharp.Radiosonde
{
    // CRC-16/CCITT-FALSE: polynomial 0x1021, initial value 0xFFFF, no reflection, no final XOR.
    public static class Crc16
    {
        public static ushort Compute(byte[] data, int offset, int length)
        {
            var crc = (ushort)0xFFFF;
            for (var i = 0; i < length; i++)
            {
                crc ^= (ushort)(data[offset + i] << 8);
                for (var bit = 0; bit < 8; bit++)
                {
                    if ((crc & 0x8000) != 0)
                    {
                        crc = (ushort)((crc << 1) ^ 0x1021);
                    }
                    else
                    {
                        crc = (ushort)(crc << 1);
                    }
                }
            }
            return crc;
        }
    }
}
