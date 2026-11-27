namespace SDRSharp.Radiosonde
{
    // One decoded telemetry frame, independent of the sonde model. A value the frame does not carry is double.NaN
    // (numbers), -1 (counts and timers), 0 (TimeUtcTicks) or "" (text).
    public sealed class SondeFrame
    {
        public long Created { get; set; } // Environment.TickCount64, ms

        public string Model { get; set; } // "RS41"

        public string Subtype { get; set; } // "RS41-SG", "RS41-SGP", ... from the calibration data; "" until received

        public string Serial { get; set; }

        public int FrameNumber { get; set; }

        public long TimeUtcTicks { get; set; } // DateTime ticks, UTC

        public double Latitude { get; set; } // deg, WGS84

        public double Longitude { get; set; } // deg, WGS84

        public double Altitude { get; set; } // m above the WGS84 ellipsoid

        public double ClimbRate { get; set; } // m/s, positive up

        public double Speed { get; set; } // m/s, horizontal

        public double Heading { get; set; } // deg from true north, 0..360

        public int Satellites { get; set; }

        public double BatteryVoltage { get; set; } // V

        public int BurstKillTimer { get; set; } // s left before the sonde switches off; -1 = inactive or unknown

        public double CalibrationPercent { get; set; } // % of the calibration fragments received

        public double Temperature { get; set; } // deg C

        public double Humidity { get; set; } // %, relative to water

        public double DewPoint { get; set; } // deg C

        public double Pressure { get; set; } // hPa

        public bool PressureEstimated { get; set; } // true: Pressure from the GPS altitude (standard atmosphere), not a sensor

        public bool XData { get; set; } // the frame carries an XDATA (auxiliary instrument) block

        public bool Encrypted { get; set; } // the frame carries an encrypted block (RS41-SGM)

        public double Range { get; set; } // m, straight line from the observer

        public double Azimuth { get; set; } // deg from true north, seen from the observer

        public double Elevation { get; set; } // deg above the observer's horizon

        public SondeFrame()
        {
            Clear();
        }

        public void Clear()
        {
            Created = 0;
            Model = "";
            Subtype = "";
            Serial = "";
            FrameNumber = -1;
            TimeUtcTicks = 0;
            Latitude = double.NaN;
            Longitude = double.NaN;
            Altitude = double.NaN;
            ClimbRate = double.NaN;
            Speed = double.NaN;
            Heading = double.NaN;
            Satellites = -1;
            BatteryVoltage = double.NaN;
            BurstKillTimer = -1;
            CalibrationPercent = 0.0;
            Temperature = double.NaN;
            Humidity = double.NaN;
            DewPoint = double.NaN;
            Pressure = double.NaN;
            PressureEstimated = false;
            XData = false;
            Encrypted = false;
            Range = double.NaN;
            Azimuth = double.NaN;
            Elevation = double.NaN;
        }

        public void CopyFrom(SondeFrame source)
        {
            Created = source.Created;
            Model = source.Model;
            Subtype = source.Subtype;
            Serial = source.Serial;
            FrameNumber = source.FrameNumber;
            TimeUtcTicks = source.TimeUtcTicks;
            Latitude = source.Latitude;
            Longitude = source.Longitude;
            Altitude = source.Altitude;
            ClimbRate = source.ClimbRate;
            Speed = source.Speed;
            Heading = source.Heading;
            Satellites = source.Satellites;
            BatteryVoltage = source.BatteryVoltage;
            BurstKillTimer = source.BurstKillTimer;
            CalibrationPercent = source.CalibrationPercent;
            Temperature = source.Temperature;
            Humidity = source.Humidity;
            DewPoint = source.DewPoint;
            Pressure = source.Pressure;
            PressureEstimated = source.PressureEstimated;
            XData = source.XData;
            Encrypted = source.Encrypted;
            Range = source.Range;
            Azimuth = source.Azimuth;
            Elevation = source.Elevation;
        }
    }
}
