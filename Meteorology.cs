using System;

namespace SDRSharp.Radiosonde
{
    // Atmospheric relations used by the PTU computation and the pressure estimate.
    public static class Meteorology
    {
        private const double G0 = 9.80665; // m/s^2, standard gravity
        private const double MolarMass = 0.0289644; // kg/mol, dry air
        private const double GasConstant = 8.3144598; // J/(mol K)

        // ISO 2533 / US Standard Atmosphere 1976 layers: base height (m), lapse rate (K/m), base pressure (Pa),
        // base temperature (K).
        private static readonly double[] LayerHeights = new double[] { 0.0, 11000.0, 20000.0, 32000.0, 47000.0, 51000.0, 71000.0 };
        private static readonly double[] LayerLapseRates = new double[] { -0.0065, 0.0, 0.001, 0.0028, 0.0, -0.0028, -0.002 };
        private static readonly double[] LayerPressures = new double[] { 101325.0, 22632.1, 5474.89, 868.02, 110.91, 66.94, 3.96 };
        private static readonly double[] LayerTemperatures = new double[] { 288.15, 216.65, 216.65, 228.65, 270.65, 270.65, 214.65 };

        // Pressure of the standard atmosphere at a geometric height, hPa (an estimate: the real atmosphere differs).
        public static double StandardPressure(double height)
        {
            var layer = LayerHeights.Length - 1;
            for (var i = 0; i < LayerHeights.Length - 1; i++)
            {
                if (height < LayerHeights[i + 1])
                {
                    layer = i;
                    break;
                }
            }

            var lapse = LayerLapseRates[layer];
            var baseTemperature = LayerTemperatures[layer];
            var basePressure = LayerPressures[layer];
            var dh = height - LayerHeights[layer];
            double pressure;
            if (lapse != 0.0)
            {
                pressure = basePressure * Math.Pow((baseTemperature + lapse * dh) / baseTemperature, -(G0 * MolarMass) / (GasConstant * lapse));
            }
            else
            {
                pressure = basePressure * Math.Exp(-G0 * MolarMass * dh / (GasConstant * baseTemperature));
            }
            return pressure * 0.01;
        }

        // Magnus formula (17.27, 237.3 deg C) dew point, deg C, from temperature (deg C) and relative humidity (%).
        public static double DewPoint(double temperature, double humidity)
        {
            var gamma = (Math.Log(humidity / 100.0) + 17.27 * temperature / (237.3 + temperature)) / 17.27;
            return 237.3 * gamma / (1.0 - gamma);
        }

        // Saturation vapour pressure over water, hPa, Hyland and Wexler with the temperature correction polynomial
        // used for the RS41 humidity sensor (sondedump physics.c wv_sat_pressure).
        public static double SaturationVapourPressure(double temperature)
        {
            var t = temperature + 273.15;
            var corrected = -0.493158 + (1.0 + 4.6094296e-3) * t - 1.3746454e-5 * t * t + 1.2743214e-8 * t * t * t;
            var pascal = Math.Exp(-5800.2206 / corrected
                + 1.3914993
                + 6.5459673 * Math.Log(corrected)
                - 4.8640239e-2 * corrected
                + 4.1764768e-5 * corrected * corrected
                - 1.4452093e-8 * corrected * corrected * corrected);
            return pascal * 0.01;
        }
    }
}
