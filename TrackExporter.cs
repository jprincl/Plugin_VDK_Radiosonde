using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace SDRSharp.Radiosonde
{
    // A copy of one track taken under TrackStore.SyncRoot, written to a file after the lock.
    public sealed class TrackSnapshot
    {
        public string Serial { get; set; }
        public TrackPoint[] Points { get; set; } // the points are immutable: the copy is of the list only
        public int BurstIndex { get; set; } // -1 = no burst detected

        // UI thread. Null when there is no such track or it has no point.
        public static TrackSnapshot Take(TrackStore store, string serial)
        {
            lock (store.SyncRoot)
            {
                var track = store.Find(serial);
                if (track == null || track.Points.Count == 0)
                {
                    return null;
                }
                var snapshot = new TrackSnapshot();
                snapshot.Serial = track.Serial;
                snapshot.Points = track.Points.ToArray();
                snapshot.BurstIndex = track.BurstIndex;
                return snapshot;
            }
        }
    }

    // GPX 1.1 and KML 2.2 files of a track: the path, and waypoints for the launch (first position), the burst (highest
    // point, once detected) and the last position received.
    public static class TrackExporter
    {
        private const string GpxNamespace = "http://www.topografix.com/GPX/1/1";
        private const string KmlNamespace = "http://www.opengis.net/kml/2.2";

        private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

        // <serial>_<yyyyMMdd>.<extension>, the date of the first point (GPS time, else reception time).
        public static string FileName(TrackSnapshot track, string extension)
        {
            var first = track.Points[0];
            var ticks = first.TimeUtcTicks != 0 ? first.TimeUtcTicks : first.ReceivedUtcTicks;
            return track.Serial + "_" + new DateTime(ticks, DateTimeKind.Utc).ToString("yyyyMMdd", Invariant) + "." + extension;
        }

        public static void WriteGpx(string path, TrackSnapshot track)
        {
            using (var writer = XmlWriter.Create(path, Settings()))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("gpx", GpxNamespace);
                writer.WriteAttributeString("version", "1.1");
                writer.WriteAttributeString("creator", "SDRSharp.Radiosonde");

                writer.WriteStartElement("metadata", GpxNamespace);
                writer.WriteElementString("name", GpxNamespace, "Radiosonde " + track.Serial);
                var firstTime = track.Points[0].TimeUtcTicks;
                if (firstTime != 0)
                {
                    writer.WriteElementString("time", GpxNamespace, IsoTime(firstTime));
                }
                writer.WriteEndElement();

                WriteGpxPoint(writer, "wpt", track.Points[0], "Launch " + track.Serial, "First position received");
                if (track.BurstIndex >= 0)
                {
                    var burst = track.Points[track.BurstIndex];
                    WriteGpxPoint(writer, "wpt", burst, "Burst " + track.Serial, "Burst at " + burst.Altitude.ToString("0", Invariant) + " m");
                }
                WriteGpxPoint(writer, "wpt", track.Points[track.Points.Length - 1], "Last " + track.Serial, "Last position received");

                writer.WriteStartElement("trk", GpxNamespace);
                writer.WriteElementString("name", GpxNamespace, track.Serial);
                writer.WriteStartElement("trkseg", GpxNamespace);
                for (var i = 0; i < track.Points.Length; i++)
                {
                    WriteGpxPoint(writer, "trkpt", track.Points[i], null, null);
                }
                writer.WriteEndElement();
                writer.WriteEndElement();

                writer.WriteEndElement();
                writer.WriteEndDocument();
            }
        }

        // GPX wptType: ele, time, name, desc in this order (GPX 1.1 schema).
        private static void WriteGpxPoint(XmlWriter writer, string element, TrackPoint point, string name, string description)
        {
            writer.WriteStartElement(element, GpxNamespace);
            writer.WriteAttributeString("lat", point.Latitude.ToString("0.0000000", Invariant));
            writer.WriteAttributeString("lon", point.Longitude.ToString("0.0000000", Invariant));
            writer.WriteElementString("ele", GpxNamespace, point.Altitude.ToString("0.0", Invariant));
            if (point.TimeUtcTicks != 0)
            {
                writer.WriteElementString("time", GpxNamespace, IsoTime(point.TimeUtcTicks));
            }
            if (name != null)
            {
                writer.WriteElementString("name", GpxNamespace, name);
            }
            if (description != null)
            {
                writer.WriteElementString("desc", GpxNamespace, description);
            }
            writer.WriteEndElement();
        }

        public static void WriteKml(string path, TrackSnapshot track)
        {
            using (var writer = XmlWriter.Create(path, Settings()))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("kml", KmlNamespace);
                writer.WriteStartElement("Document", KmlNamespace);
                writer.WriteElementString("name", KmlNamespace, "Radiosonde " + track.Serial);

                // KML colours are aabbggrr.
                WriteKmlStyle(writer, "ascent", "ff3c14dc", "403c14dc");
                WriteKmlStyle(writer, "descent", "ffdc7814", "40dc7814");

                var last = track.Points.Length - 1;
                var burst = track.BurstIndex;
                WriteKmlLine(writer, "Ascent", "#ascent", track.Points, 0, burst >= 0 ? burst : last);
                if (burst >= 0 && burst < last)
                {
                    WriteKmlLine(writer, "Descent", "#descent", track.Points, burst, last);
                }

                WriteKmlPoint(writer, "Launch", track.Points[0]);
                if (burst >= 0)
                {
                    WriteKmlPoint(writer, "Burst " + track.Points[burst].Altitude.ToString("0", Invariant) + " m", track.Points[burst]);
                }
                WriteKmlPoint(writer, "Last", track.Points[last]);

                writer.WriteEndElement();
                writer.WriteEndElement();
                writer.WriteEndDocument();
            }
        }

        private static void WriteKmlStyle(XmlWriter writer, string id, string lineColor, string polyColor)
        {
            writer.WriteStartElement("Style", KmlNamespace);
            writer.WriteAttributeString("id", id);
            writer.WriteStartElement("LineStyle", KmlNamespace);
            writer.WriteElementString("color", KmlNamespace, lineColor);
            writer.WriteElementString("width", KmlNamespace, "3");
            writer.WriteEndElement();
            writer.WriteStartElement("PolyStyle", KmlNamespace);
            writer.WriteElementString("color", KmlNamespace, polyColor);
            writer.WriteEndElement();
            writer.WriteEndElement();
        }

        // Points first .. last inclusive, extruded to the ground, heights absolute.
        private static void WriteKmlLine(XmlWriter writer, string name, string style, TrackPoint[] points, int first, int last)
        {
            writer.WriteStartElement("Placemark", KmlNamespace);
            writer.WriteElementString("name", KmlNamespace, name);
            writer.WriteElementString("styleUrl", KmlNamespace, style);
            writer.WriteStartElement("LineString", KmlNamespace);
            writer.WriteElementString("extrude", KmlNamespace, "1");
            writer.WriteElementString("altitudeMode", KmlNamespace, "absolute");
            var coordinates = new StringBuilder();
            for (var i = first; i <= last; i++)
            {
                AppendCoordinate(coordinates, points[i]);
                coordinates.Append(' ');
            }
            writer.WriteElementString("coordinates", KmlNamespace, coordinates.ToString().Trim());
            writer.WriteEndElement();
            writer.WriteEndElement();
        }

        private static void WriteKmlPoint(XmlWriter writer, string name, TrackPoint point)
        {
            writer.WriteStartElement("Placemark", KmlNamespace);
            writer.WriteElementString("name", KmlNamespace, name);
            if (point.TimeUtcTicks != 0)
            {
                writer.WriteStartElement("TimeStamp", KmlNamespace);
                writer.WriteElementString("when", KmlNamespace, IsoTime(point.TimeUtcTicks));
                writer.WriteEndElement();
            }
            writer.WriteStartElement("Point", KmlNamespace);
            writer.WriteElementString("extrude", KmlNamespace, "1");
            writer.WriteElementString("altitudeMode", KmlNamespace, "absolute");
            var coordinates = new StringBuilder();
            AppendCoordinate(coordinates, point);
            writer.WriteElementString("coordinates", KmlNamespace, coordinates.ToString());
            writer.WriteEndElement();
            writer.WriteEndElement();
        }

        private static void AppendCoordinate(StringBuilder sb, TrackPoint point)
        {
            sb.Append(point.Longitude.ToString("0.0000000", Invariant)).Append(',');
            sb.Append(point.Latitude.ToString("0.0000000", Invariant)).Append(',');
            sb.Append(point.Altitude.ToString("0.0", Invariant));
        }

        private static string IsoTime(long ticks)
        {
            return new DateTime(ticks, DateTimeKind.Utc).ToString("yyyy-MM-ddTHH:mm:ssZ", Invariant);
        }

        private static XmlWriterSettings Settings()
        {
            var settings = new XmlWriterSettings();
            settings.Indent = true;
            settings.Encoding = new UTF8Encoding(false);
            return settings;
        }
    }
}
