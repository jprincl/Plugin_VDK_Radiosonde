namespace SDRSharp.Radiosonde
{
    // RS41 PTU block to temperature, humidity and pressure. Each sensor is read as three 24-bit counts: the sensor and
    // two reference elements; (main - ref1) / (ref2 - ref1) maps the sensor onto the reference values from the
    // calibration. Formulas: sondedump sonde/rs41/parser.c; the pressure polynomial agrees with rs1729/RS rs41mod.c
    // get_P. Results are NaN when the references give no span.
    public static class Rs41Ptu
    {
        // block: frame bytes, payload starting at offset; 12 counts of 3 bytes, then the pressure sensor temperature.
        private const int TemperatureMain = 0;
        private const int HumidityMain = 9;
        private const int HumidityTemperatureMain = 18;
        private const int PressureMain = 27;
        private const int PressureTemperature = 38; // short, 0.01 deg C; rs41mod.c (sondedump reads offset 39)

        public const int MinLength = 42;

        // Air temperature, deg C.
        public static double Temperature(byte[] block, int offset, Rs41Calibration calibration)
        {
            var span = Span(block, offset + TemperatureMain);
            if (double.IsNaN(span))
            {
                return double.NaN;
            }

            var r0 = calibration.TemperatureReference(0);
            var r1 = calibration.TemperatureReference(1);
            var resistance = (r0 + (r1 - r0) * span) * calibration.TemperatureCoefficient(0);
            var uncalibrated = calibration.TemperaturePolynomial(0)
                + calibration.TemperaturePolynomial(1) * resistance
                + calibration.TemperaturePolynomial(2) * resistance * resistance;
            return Correct(uncalibrated, calibration, false);
        }

        // Temperature of the humidity sensor, deg C, before its correction polynomial.
        public static double HumiditySensorTemperature(byte[] block, int offset, Rs41Calibration calibration)
        {
            var span = Span(block, offset + HumidityTemperatureMain);
            if (double.IsNaN(span))
            {
                return double.NaN;
            }

            var r0 = calibration.TemperatureReference(0);
            var r1 = calibration.TemperatureReference(1);
            if (r0 == 0.0f || r1 == 0.0f)
            {
                return double.NaN;
            }
            var resistance = (r0 + (r1 - r0) * span) * calibration.HumidityTemperatureCoefficient(0);
            return calibration.HumidityTemperaturePolynomial(0)
                + calibration.HumidityTemperaturePolynomial(1) * resistance
                + calibration.HumidityTemperaturePolynomial(2) * resistance * resistance;
        }

        // Relative humidity over water, %, 0..100: the sensor capacitance through the calibration matrix at the
        // sensor's temperature, then scaled from the sensor's temperature to the air temperature by the ratio of the
        // saturation vapour pressures.
        public static double Humidity(byte[] block, int offset, Rs41Calibration calibration, double airTemperature)
        {
            var span = Span(block, offset + HumidityMain);
            var sensorTemperature = HumiditySensorTemperature(block, offset, calibration);
            if (double.IsNaN(span) || double.IsNaN(sensorTemperature) || double.IsNaN(airTemperature))
            {
                return double.NaN;
            }

            var correctedSensorTemperature = Correct(sensorTemperature, calibration, true);
            var c0 = calibration.HumidityReference(0);
            var c1 = calibration.HumidityReference(1);
            var capacitance = c0 + span * (c1 - c0);
            var relativeCapacitance = (capacitance / calibration.HumidityCapacitance(0) - 1.0) * calibration.HumidityCapacitance(1);
            var scaledTemperature = (correctedSensorTemperature - 20.0) / 180.0;

            var humidity = 0.0;
            var capacitancePower = 1.0;
            for (var i = 0; i < 7; i++)
            {
                var temperaturePower = 1.0;
                for (var j = 0; j < 6; j++)
                {
                    humidity += capacitancePower * temperaturePower * calibration.HumidityMatrix(i, j);
                    temperaturePower *= scaledTemperature;
                }
                capacitancePower *= relativeCapacitance;
            }

            humidity *= Meteorology.SaturationVapourPressure(sensorTemperature) / Meteorology.SaturationVapourPressure(airTemperature);
            if (humidity < 0.0)
            {
                return 0.0;
            }
            if (humidity > 100.0)
            {
                return 100.0;
            }
            return humidity;
        }

        // Pressure from the RS41-SGP sensor, hPa.
        public static double Pressure(byte[] block, int offset, Rs41Calibration calibration)
        {
            var main = Count(block, offset + PressureMain);
            if (main == 0)
            {
                return double.NaN;
            }
            var span = Span(block, offset + PressureMain);
            if (double.IsNaN(span) || span == 0.0)
            {
                return double.NaN;
            }

            var pt = (short)(block[offset + PressureTemperature] | (block[offset + PressureTemperature + 1] << 8)) * 0.01;
            var pt2 = pt * pt;
            var pt3 = pt2 * pt;
            var p0 = calibration.PressureCoefficient(0) + calibration.PressureCoefficient(7) * pt + calibration.PressureCoefficient(11) * pt2 + calibration.PressureCoefficient(15) * pt3;
            var p1 = calibration.PressureCoefficient(1) + calibration.PressureCoefficient(8) * pt + calibration.PressureCoefficient(12) * pt2 + calibration.PressureCoefficient(16) * pt3;
            var p2 = calibration.PressureCoefficient(2) + calibration.PressureCoefficient(9) * pt + calibration.PressureCoefficient(13) * pt2 + calibration.PressureCoefficient(17) * pt3;
            var p3 = calibration.PressureCoefficient(3) + calibration.PressureCoefficient(10) * pt + calibration.PressureCoefficient(14) * pt2;
            var p4 = (double)calibration.PressureCoefficient(4);
            var p5 = (double)calibration.PressureCoefficient(5);

            var x = calibration.PressureCoefficient(6) / span;
            return p0 + x * (p1 + x * (p2 + x * (p3 + x * (p4 + x * p5))));
        }

        // t + c1 + c2 t + c3 t^2 + ... + c6 t^5, the correction of a platinum sensor's temperature.
        private static double Correct(double uncalibrated, Rs41Calibration calibration, bool humiditySensor)
        {
            var sum = 0.0;
            for (var i = 6; i > 0; i--)
            {
                var coefficient = humiditySensor ? calibration.HumidityTemperatureCoefficient(i) : calibration.TemperatureCoefficient(i);
                sum = sum * uncalibrated + coefficient;
            }
            return sum + uncalibrated;
        }

        // (main - ref1) / (ref2 - ref1) of the three counts at offset; NaN when ref2 = ref1.
        private static double Span(byte[] block, int offset)
        {
            var main = (double)Count(block, offset);
            var ref1 = (double)Count(block, offset + 3);
            var ref2 = (double)Count(block, offset + 6);
            if (ref2 == ref1)
            {
                return double.NaN;
            }
            return (main - ref1) / (ref2 - ref1);
        }

        private static int Count(byte[] block, int offset)
        {
            return block[offset] | (block[offset + 1] << 8) | (block[offset + 2] << 16);
        }
    }
}
