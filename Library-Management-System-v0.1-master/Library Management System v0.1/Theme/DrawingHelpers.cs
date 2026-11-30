using System.Drawing.Drawing2D;

namespace Library_Management_System_v0._1.Theme
{
    internal static class DrawingHelpers
    {
        public static GraphicsPath RoundedRectangle(RectangleF bounds, float radius)
        {
            var path = new GraphicsPath();
            float d = Math.Max(0, Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height)));
            if (d < 1)
            {
                path.AddRectangle(bounds);
                return path;
            }
            path.AddArc(bounds.Left, bounds.Top, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Top, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Color Darken(Color color, float amount = 0.25f) =>
            Color.FromArgb(color.A,
                (int)(color.R * (1 - amount)),
                (int)(color.G * (1 - amount)),
                (int)(color.B * (1 - amount)));

        public static void DrawFocusRing(Graphics graphics, Rectangle bounds, float radius = 10f)
        {
            float scale = graphics.DpiX / 96f;
            int offset = Math.Max(1, (int)Math.Round(2f * scale));
            bounds.Inflate(-offset, -offset);
            using var path = RoundedRectangle(bounds, radius * scale);
            using var pen = new Pen(ThemeTokens.Maroon, 3f * scale);
            graphics.DrawPath(pen, path);
        }
    }
}
