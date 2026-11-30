using System.ComponentModel;

using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Library_Management_System_v0._1.Controls
{
    public enum LoanBadgeKind { OnTime, DueSoon, Overdue, Out }

    /// <summary>Owner-drawn pill for loan status labels and the returns grid.</summary>
    [DesignerCategory("Code")]
    [ToolboxItem(true)]
    public class StatusBadge : Control
    {
        private LoanBadgeKind _kind;
        public StatusBadge()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(130, 26);
            Font = ThemeTokens.BodyFont(9f, FontStyle.Bold);
            Text = "On time";
        }

        [Category("Appearance"), DefaultValue(LoanBadgeKind.OnTime)]
        public LoanBadgeKind Kind { get => _kind; set { _kind = value; Invalidate(); } }

        public static void Draw(Graphics graphics, Rectangle bounds, string text, LoanBadgeKind kind, Font? font = null)
        {
            Color background = kind switch
            {
                LoanBadgeKind.OnTime => ThemeTokens.OnTimeFill,
                LoanBadgeKind.DueSoon => ThemeTokens.DueSoonFill,
                LoanBadgeKind.Out => ThemeTokens.SelectedRow,
                _ => ThemeTokens.OverdueFill
            };
            Color foreground = kind switch
            {
                LoanBadgeKind.OnTime => ThemeTokens.Available,
                LoanBadgeKind.DueSoon => ThemeTokens.DueSoonText,
                LoanBadgeKind.Out => ThemeTokens.Maroon,
                _ => ThemeTokens.Error
            };
            var rect = new RectangleF(bounds.X + 1, bounds.Y + 2, Math.Max(0, bounds.Width - 2), Math.Max(0, bounds.Height - 4));
            using var path = DrawingHelpers.RoundedRectangle(rect, rect.Height / 2f);
            using var fill = new SolidBrush(background);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            graphics.FillPath(fill, path);
            using var ownedFont = font == null ? ThemeTokens.BodyFont(9f, FontStyle.Bold) : null;
            TextRenderer.DrawText(graphics, text, font ?? ownedFont!, Rectangle.Inflate(Rectangle.Round(rect), -8, 0), foreground,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Draw(e.Graphics, ClientRectangle, Text, Kind, Font);
        }
    }
}
