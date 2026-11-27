using System;

namespace SDRSharp.Radiosonde
{
    // WGS84 conversions: ECEF position and velocity to latitude / longitude / height and to speed / heading / climb;
    // look angles from an observer. Degrees, metres, m/s.
    public static class Geodesy
    {
        private const double A = 6378137.0; // m, WGS84 semi-major axis
        private const double F = 1.0 / 298.257223563; // WGS84 flattening
        private const double B = A * (1.0 - F);
        private const double ESquared = (A * A - B * B) / (A * A);
        private const double EPrimeSquared = (A * A - B * B) / (B * B);
        private const double DegreesPerRadian = 180.0 / Math.PI;

        // Bowring's closed form. Returns false for a position at the Earth's centre or on an axis (no fix).
        public static bool EcefToGeodetic(double x, double y, double z, out double latitude, out double longitude, out double height)
        {
            latitude = double.NaN;
            longitude = double.NaN;
            height = double.NaN;
            if (x == 0.0 || y == 0.0 || z == 0.0)
            {
                return false;
            }

            var p = Math.Sqrt(x * x + y * y);
            var theta = Math.Atan2(z * A, p * B);
            var sinTheta = Math.Sin(theta);
            var cosTheta = Math.Cos(theta);
            var phi = Math.Atan2(z + EPrimeSquared * B * sinTheta * sinTheta * sinTheta, p - ESquared * A * cosTheta * cosTheta * cosTheta);
            var sinPhi = Math.Sin(phi);
            var n = A / Math.Sqrt(1.0 - ESquared * sinPhi * sinPhi);

            latitude = phi * DegreesPerRadian;
            longitude = Math.Atan2(y, x) * DegreesPerRadian;
            height = p / Math.Cos(phi) - n;
            return true;
        }

        // ECEF velocity (m/s) to horizontal speed (m/s), heading (deg from true north) and climb rate (m/s, up).
        public static void EcefVelocity(double latitude, double longitude, double vx, double vy, double vz, out double speed, out double heading, out double climb)
        {
            var lat = latitude / DegreesPerRadian;
            var lon = longitude / DegreesPerRadian;
            var sinLat = Math.Sin(lat);
            var cosLat = Math.Cos(lat);
            var sinLon = Math.Sin(lon);
            var cosLon = Math.Cos(lon);

            climb = vx * cosLat * cosLon + vy * cosLat * sinLon + vz * sinLat;
            var north = -vx * sinLat * cosLon - vy * sinLat * sinLon + vz * cosLat;
            var east = -vx * sinLon + vy * cosLon;

            speed = Math.Sqrt(north * north + east * east);
            heading = Math.Atan2(east, north) * DegreesPerRadian;
            if (heading < 0.0)
            {
                heading += 360.0;
            }
        }

        public static void GeodeticToEcef(double latitude, double longitude, double height, out double x, out double y, out double z)
        {
            var lat = latitude / DegreesPerRadian;
            var lon = longitude / DegreesPerRadian;
            var sinLat = Math.Sin(lat);
            var n = A / Math.Sqrt(1.0 - ESquared * sinLat * sinLat);
            x = (n + height) * Math.Cos(lat) * Math.Cos(lon);
            y = (n + height) * Math.Cos(lat) * Math.Sin(lon);
            z = (1.0 - ESquared) * (n + height) * sinLat;
        }

        // Azimuth (deg from true north, 0..360), elevation (deg above the local horizon) and straight-line range (m)
        // of a target seen from an observer.
        public static void LookAngles(double latitude, double longitude, double height, double observerLatitude, double observerLongitude, double observerHeight, out double azimuth, out double elevation, out double range)
        {
            double x;
            double y;
            double z;
            double x0;
            double y0;
            double z0;
            GeodeticToEcef(latitude, longitude, height, out x, out y, out z);
            GeodeticToEcef(observerLatitude, observerLongitude, observerHeight, out x0, out y0, out z0);

            var lat0 = observerLatitude / DegreesPerRadian;
            var lon0 = observerLongitude / DegreesPerRadian;
            var dx = x - x0;
            var dy = y - y0;
            var dz = z - z0;

            var east = -Math.Sin(lon0) * dx + Math.Cos(lon0) * dy;
            var north = -Math.Sin(lat0) * Math.Cos(lon0) * dx - Math.Sin(lat0) * Math.Sin(lon0) * dy + Math.Cos(lat0) * dz;
            var up = Math.Cos(lat0) * Math.Cos(lon0) * dx + Math.Cos(lat0) * Math.Sin(lon0) * dy + Math.Sin(lat0) * dz;

            range = Math.Sqrt(east * east + north * north + up * up);
            azimuth = Math.Atan2(east, north) * DegreesPerRadian;
            if (azimuth < 0.0)
            {
                azimuth += 360.0;
            }
            elevation = Math.Atan2(up, Math.Sqrt(east * east + north * north)) * DegreesPerRadian;
        }
    }
}
