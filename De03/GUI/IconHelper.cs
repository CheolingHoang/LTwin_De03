using System.Drawing;
using System.Drawing.Drawing2D;

namespace De03.GUI
{
    internal static class IconHelper
    {
        public static Bitmap CreateAddIcon()
        {
            var bmp = NewCanvas(out var g);
            using (g)
            using (var fill = new SolidBrush(Color.FromArgb(65, 72, 82)))
            using (var pen = new Pen(Color.White, 2.2f))
            {
                g.FillEllipse(fill, 1, 1, 16, 16);
                g.DrawLine(pen, 9, 5, 9, 13);
                g.DrawLine(pen, 5, 9, 13, 9);
            }
            return bmp;
        }

        public static Bitmap CreateEditIcon()
        {
            var bmp = NewCanvas(out var g);
            using (g)
            using (var pen = new Pen(Color.FromArgb(65, 72, 82), 1.8f))
            using (var tip = new SolidBrush(Color.FromArgb(65, 72, 82)))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawPolygon(pen, new[]
                {
                    new PointF(3.5f, 14.5f),
                    new PointF(5.0f, 10.5f),
                    new PointF(12.5f, 3.0f),
                    new PointF(15.0f, 5.5f),
                    new PointF(7.5f, 13.0f)
                });
                g.FillPolygon(tip, new[]
                {
                    new PointF(3.2f, 14.8f),
                    new PointF(4.6f, 11.4f),
                    new PointF(6.6f, 13.4f)
                });
            }
            return bmp;
        }

        public static Bitmap CreateDeleteIcon()
        {
            var bmp = NewCanvas(out var g);
            using (g)
            using (var pen = new Pen(Color.FromArgb(65, 72, 82), 1.6f))
            {
                g.DrawLine(pen, 3.5f, 4.5f, 14.5f, 4.5f);
                g.DrawRectangle(pen, 6.5f, 2.5f, 5.0f, 2.0f);
                g.DrawRectangle(pen, 4.8f, 5.0f, 8.4f, 10.5f);
                g.DrawLine(pen, 7.3f, 7.2f, 7.3f, 13.2f);
                g.DrawLine(pen, 10.7f, 7.2f, 10.7f, 13.2f);
            }
            return bmp;
        }

        public static Bitmap CreateSaveIcon()
        {
            var bmp = NewCanvas(out var g);
            using (g)
            using (var pen = new Pen(Color.FromArgb(65, 72, 82), 1.6f))
            using (var fill = new SolidBrush(Color.FromArgb(65, 72, 82)))
            {
                g.DrawPolygon(pen, new[]
                {
                    new PointF(2.5f, 2.5f),
                    new PointF(13.0f, 2.5f),
                    new PointF(15.5f, 5.0f),
                    new PointF(15.5f, 15.5f),
                    new PointF(2.5f, 15.5f)
                });
                g.FillRectangle(fill, 5.5f, 2.8f, 6.0f, 4.2f);
                g.DrawRectangle(pen, 4.8f, 10.0f, 8.4f, 5.2f);
            }
            return bmp;
        }

        public static Bitmap CreateCancelIcon()
        {
            var bmp = NewCanvas(out var g);
            using (g)
            using (var pen = new Pen(Color.FromArgb(65, 72, 82), 1.9f))
            using (var fill = new SolidBrush(Color.FromArgb(65, 72, 82)))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawArc(pen, 3.5f, 4.5f, 11.0f, 10.5f, 200, 240);
                g.FillPolygon(fill, new[]
                {
                    new PointF(2.0f, 8.5f),
                    new PointF(6.5f, 5.0f),
                    new PointF(6.8f, 10.2f)
                });
            }
            return bmp;
        }

        public static Bitmap CreateExitIcon()
        {
            var bmp = NewCanvas(out var g);
            using (g)
            using (var pen = new Pen(Color.FromArgb(65, 72, 82), 1.6f))
            using (var fill = new SolidBrush(Color.FromArgb(65, 72, 82)))
            {
                g.DrawRectangle(pen, 2.8f, 2.5f, 7.8f, 13.0f);
                g.DrawLine(pen, 9.5f, 9.0f, 15.5f, 9.0f);
                g.FillPolygon(fill, new[]
                {
                    new PointF(16.2f, 9.0f),
                    new PointF(12.8f, 6.2f),
                    new PointF(12.8f, 11.8f)
                });
            }
            return bmp;
        }

        public static Bitmap CreateSearchIcon()
        {
            var bmp = NewCanvas(out var g);
            using (g)
            using (var pen = new Pen(Color.FromArgb(65, 72, 82), 1.9f))
            {
                pen.EndCap = LineCap.Round;
                g.DrawEllipse(pen, 3.0f, 3.0f, 8.8f, 8.8f);
                g.DrawLine(pen, 10.6f, 10.6f, 15.2f, 15.2f);
            }
            return bmp;
        }

        public static Bitmap CreateReloadIcon()
        {
            var bmp = NewCanvas(out var g);
            using (g)
            using (var pen = new Pen(Color.FromArgb(65, 72, 82), 1.8f))
            using (var fill = new SolidBrush(Color.FromArgb(65, 72, 82)))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawArc(pen, 3.0f, 3.0f, 12.0f, 12.0f, -45, 290);
                g.FillPolygon(fill, new[]
                {
                    new PointF(15.2f, 6.8f),
                    new PointF(10.8f, 5.2f),
                    new PointF(14.2f, 2.2f)
                });
            }
            return bmp;
        }

        private static Bitmap NewCanvas(out Graphics g)
        {
            var bmp = new Bitmap(18, 18);
            g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            return bmp;
        }
    }
}
