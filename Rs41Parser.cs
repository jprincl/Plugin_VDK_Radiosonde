using System;
using System.Text;

namespace SDRSharp.Radiosonde
{
    // RS41 frame payload: a chain of blocks (type, length, payload, CRC-16 little-endian over the payload) from
    // byte 57 to the end of the frame. Block types and layouts: sondedump sonde/rs41/protocol.h, cross-checked against
    // rs1729/RS rs41mod.c (positions pos_*). A block is used only when its CRC is good.
    public sealed class Rs41Parser
    {
        public const int FirstBlockOffset = 57;

        private const byte BlockEmpty = 0x76; // zero padding
        private const byte BlockStatus = 0x79; // frame number, serial, battery, calibration fragment
        private const byte BlockPtu = 0x7A; // temperature, humidity, pressure counts
        private const byte BlockGpsPosition = 0x7B; // ECEF position and velocity, satellites
        private const byte BlockGpsInfo = 0x7C; // GPS week and time of week
        private const byte BlockXData = 0x7E; // auxiliary instruments (ASCII)
        private const byte BlockEncrypted = 0x80; // RS41-SGM encrypted payload

        private const int StatusMinLength = 40;
        private const int GpsPositionMinLength = 21;
        private const int GpsInfoMinLength = 6;
        private const int SerialLength = 8;
        private const int GpsLeapSeconds = 18; // s, GPS time - UTC since 2017-01-01 (IERS Bulletin C)

        private static readonly long GpsEpochTicks = new DateTime(1980, 1, 6, 0, 0, 0, DateTimeKind.Utc).Ticks;

        private readonly Rs41Calibration _calibration = new Rs41Calibration();
        private readonly byte[] _serialBytes = new byte[SerialLength];
        private string _serial = "";

        public Rs41Calibration Calibration => _calibration;

        public void Clear()
        {
            _calibration.Clear();
            Array.Clear(_serialBytes, 0, SerialLength);
            _serial = "";
        }

        // Fills frame and the block list of status from frame bytes [0, length). Returns true when the status block
        // passed its CRC (the frame number and serial are valid).
        public bool Parse(byte[] data, int length, DecoderStatus status, SondeFrame frame)
        {
            frame.Clear();
            frame.Model = "RS41";

            var statusOk = false;
            var ptuOffset = -1;
            var blocks = 0;
            var position = FirstBlockOffset;

            while (position + 4 <= length)
            {
                var type = data[position];
                var blockLength = data[position + 1];
                var payload = position + 2;
                var end = payload + blockLength;
                var crcOk = end + 2 <= length && Crc16.Compute(data, payload, blockLength) == (data[end] | (data[end + 1] << 8));

                if (blocks < DecoderStatus.MaxBlocks)
                {
                    status.BlockTypes[blocks] = type;
                    status.BlockLengths[blocks] = blockLength;
                    status.BlockCrcOk[blocks] = crcOk ? (byte)1 : (byte)0;
                    blocks++;
                }

                if (!crcOk)
                {
                    if (status.CrcErrors < int.MaxValue)
                    {
                        status.CrcErrors++;
                    }
                }
                else
                {
                    switch (type)
                    {
                        case BlockStatus:
                            if (blockLength >= StatusMinLength)
                            {
                                ParseStatus(data, payload, frame);
                                statusOk = true;
                            }
                            break;

                        case BlockPtu:
                            if (blockLength >= Rs41Ptu.MinLength)
                            {
                                ptuOffset = payload;
                            }
                            break;

                        case BlockGpsPosition:
                            if (blockLength >= GpsPositionMinLength)
                            {
                                ParseGpsPosition(data, payload, frame);
                            }
                            break;

                        case BlockGpsInfo:
                            if (blockLength >= GpsInfoMinLength)
                            {
                                var week = data[payload] | (data[payload + 1] << 8);
                                var milliseconds = (long)ReadUInt32(data, payload + 2);
                                frame.TimeUtcTicks = GpsEpochTicks + week * 7L * TimeSpan.TicksPerDay + milliseconds * TimeSpan.TicksPerMillisecond - GpsLeapSeconds * TimeSpan.TicksPerSecond;
                            }
                            break;

                        case BlockXData:
                            frame.XData = true;
                            break;

                        case BlockEncrypted:
                            frame.Encrypted = true;
                            break;

                        case BlockEmpty:
                            break;
                    }
                }

                position = end + 2;
            }
            status.BlockCount = blocks;

            frame.Subtype = _calibration.Subtype;
            frame.CalibrationPercent = _calibration.Percent;
            frame.BurstKillTimer = _calibration.BurstKillTimer;

            if (ptuOffset >= 0 && _calibration.IsComplete)
            {
                ComputePtu(data, ptuOffset, frame);
            }

            return statusOk;
        }

        private void ParseStatus(byte[] data, int payload, SondeFrame frame)
        {
            var serialChanged = false;
            for (var i = 0; i < SerialLength; i++)
            {
                var value = data[payload + 2 + i];
                if (_serialBytes[i] != value)
                {
                    _serialBytes[i] = value;
                    serialChanged = true;
                }
            }
            if (serialChanged)
            {
                // Another sonde: its calibration starts from nothing (rs41mod.c get_SondeID does the same).
                _calibration.Clear();
                var serialLength = 0;
                while (serialLength < SerialLength && _serialBytes[serialLength] >= 0x20 && _serialBytes[serialLength] < 0x7F)
                {
                    serialLength++;
                }
                _serial = Encoding.ASCII.GetString(_serialBytes, 0, serialLength);
            }

            frame.FrameNumber = data[payload] | (data[payload + 1] << 8);
            frame.Serial = _serial;
            frame.BatteryVoltage = data[payload + 10] * 0.1;
            _calibration.Store(data[payload + 23], data, payload + 24);
        }

        private static void ParseGpsPosition(byte[] data, int payload, SondeFrame frame)
        {
            var x = ReadInt32(data, payload) * 0.01;
            var y = ReadInt32(data, payload + 4) * 0.01;
            var z = ReadInt32(data, payload + 8) * 0.01;
            var vx = ReadInt16(data, payload + 12) * 0.01;
            var vy = ReadInt16(data, payload + 14) * 0.01;
            var vz = ReadInt16(data, payload + 16) * 0.01;

            double latitude;
            double longitude;
            double height;
            if (!Geodesy.EcefToGeodetic(x, y, z, out latitude, out longitude, out height))
            {
                return;
            }

            double speed;
            double heading;
            double climb;
            Geodesy.EcefVelocity(latitude, longitude, vx, vy, vz, out speed, out heading, out climb);

            frame.Latitude = latitude;
            frame.Longitude = longitude;
            frame.Altitude = height;
            frame.Speed = speed;
            frame.Heading = heading;
            frame.ClimbRate = climb;
            frame.Satellites = data[payload + 18];
        }

        private void ComputePtu(byte[] data, int payload, SondeFrame frame)
        {
            var temperature = Rs41Ptu.Temperature(data, payload, _calibration);
            frame.Temperature = temperature;
            frame.Humidity = Rs41Ptu.Humidity(data, payload, _calibration, temperature);
            if (!double.IsNaN(frame.Humidity) && frame.Humidity > 0.0 && !double.IsNaN(temperature))
            {
                frame.DewPoint = Meteorology.DewPoint(temperature, frame.Humidity);
            }

            if (_calibration.HasPressureSensor)
            {
                frame.Pressure = Rs41Ptu.Pressure(data, payload, _calibration);
            }
            else if (!double.IsNaN(frame.Altitude))
            {
                frame.Pressure = Meteorology.StandardPressure(frame.Altitude);
                frame.PressureEstimated = true;
            }
        }

        private static int ReadInt32(byte[] data, int offset)
        {
            return data[offset] | (data[offset + 1] << 8) | (data[offset + 2] << 16) | (data[offset + 3] << 24);
        }

        private static uint ReadUInt32(byte[] data, int offset)
        {
            return (uint)ReadInt32(data, offset);
        }

        private static short ReadInt16(byte[] data, int offset)
        {
            return (short)(data[offset] | (data[offset + 1] << 8));
        }
    }
}
