using System.ComponentModel;

using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Library_Management_System_v0._1.Controls
{
    [DesignerCategory("Code")]
    [ToolboxItem(true)]
    public class ReceiptPlaceholder : Control
    {
        public ReceiptPlaceholder()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            ForeColor = ThemeTokens.Muted;
            Font = ThemeTokens.BodyFont(10F);
            Text = "The receipt appears here once you select a borrowing record.";
            MinimumSize = new Size(280, 220);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            float scale = DeviceDpi / 96f;
            var bounds = new RectangleF(2 * scale, 2 * scale, Width - 4 * scale, Height - 4 * scale);
            using var path = DrawingHelpers.RoundedRectangle(bounds, 12 * scale);
            using (var pen = new Pen(ThemeTokens.Line, 2f * scale) { DashStyle = DashStyle.Dash }) g.DrawPath(pen, path);
            int inset = (int)Math.Round(24 * scale);
            var textBounds = Rectangle.Inflate(ClientRectangle, -inset, -inset);
            TextRenderer.DrawText(g, Text, Font, textBounds, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }
    }
}
