using System.Drawing;
using System.Drawing.Drawing2D;

namespace SDRSharp.Radiosonde
{
    // Button icons drawn at run time in the theme's text colour, one set per theme (redrawn on "ThemeIsDark").
    public static class IconPainter
    {
        public const int Size = 24; // px

        // Circular arrow: start again.
        public static Bitmap Reset(Color color)
        {
            var bitmap = new Bitmap(Size, Size);
            using (var g = Begin(bitmap))
            {
                using (var pen = new Pen(color, 2.0f))
                {
                    g.DrawArc(pen, 5, 5, 14, 14, -60, 300);
                }
                using (var brush = new SolidBrush(color))
                {
                    g.FillPolygon(brush, new PointF[] { new PointF(13.0f, 1.5f), new PointF(19.5f, 5.5f), new PointF(13.0f, 9.5f) });
                }
            }
            return bitmap;
        }

        // Arrow down into a tray: save a copy.
        public static Bitmap Export(Color color)
        {
            var bitmap = new Bitmap(Size, Size);
            using (var g = Begin(bitmap))
            {
                using (var pen = new Pen(color, 2.0f))
                {
                    g.DrawLine(pen, 12.0f, 3.0f, 12.0f, 14.0f);
                    g.DrawLines(pen, new PointF[] { new PointF(4.0f, 14.0f), new PointF(4.0f, 20.0f), new PointF(20.0f, 20.0f), new PointF(20.0f, 14.0f) });
                }
                using (var brush = new SolidBrush(color))
                {
                    g.FillPolygon(brush, new PointF[] { new PointF(7.0f, 10.0f), new PointF(17.0f, 10.0f), new PointF(12.0f, 16.0f) });
                }
            }
            return bitmap;
        }

        // Folder outline: choose a folder.
        public static Bitmap Folder(Color color)
        {
            var bitmap = new Bitmap(Size, Size);
            using (var g = Begin(bitmap))
            {
                using (var pen = new Pen(color, 2.0f))
                {
                    pen.LineJoin = LineJoin.Round;
                    g.DrawPolygon(pen, new PointF[]
                    {
                        new PointF(3.0f, 6.0f), new PointF(9.0f, 6.0f), new PointF(11.0f, 8.0f), new PointF(21.0f, 8.0f),
                        new PointF(21.0f, 19.0f), new PointF(3.0f, 19.0f)
                    });
                }
            }
            return bitmap;
        }

        // Folded map with a location pin: show / hide the map.
        public static Bitmap Map(Color color)
        {
            var bitmap = new Bitmap(Size, Size);
            using (var g = Begin(bitmap))
            {
                using (var pen = new Pen(color, 1.6f))
                {
                    pen.LineJoin = LineJoin.Round;
                    g.DrawPolygon(pen, new PointF[]
                    {
                        new PointF(2.0f, 6.0f), new PointF(8.0f, 4.0f), new PointF(16.0f, 6.0f), new PointF(22.0f, 4.0f),
                        new PointF(22.0f, 19.0f), new PointF(16.0f, 21.0f), new PointF(8.0f, 19.0f), new PointF(2.0f, 21.0f)
                    });
                    g.DrawLine(pen, 8.0f, 4.0f, 8.0f, 19.0f);
                    g.DrawLine(pen, 16.0f, 6.0f, 16.0f, 21.0f);
                }
                using (var brush = new SolidBrush(color))
                {
                    g.FillEllipse(brush, 9.5f, 7.0f, 5.0f, 5.0f);
                    g.FillPolygon(brush, new PointF[] { new PointF(10.0f, 10.5f), new PointF(14.0f, 10.5f), new PointF(12.0f, 15.0f) });
                }
            }
            return bitmap;
        }

        private static Graphics Begin(Bitmap bitmap)
        {
            var g = Graphics.FromImage(bitmap);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            return g;
        }
    }
}
