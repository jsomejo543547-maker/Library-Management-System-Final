using System.ComponentModel;

using System.Drawing.Drawing2D;

namespace Library_Management_System_v0._1.Controls
{
    /// <summary>Decorative owner-drawn barcode used on the receipt preview.</summary>
    [DesignerCategory("Code")]
    [ToolboxItem(true)]
    public class ReceiptBarcode : Control
    {
        private static readonly int[] Pattern = { 2, 1, 1, 3, 2, 1, 4, 1, 1, 2, 3, 1, 2, 1, 1, 4, 2, 1, 3, 1, 1, 2, 4, 1, 2, 1, 3, 1, 1, 3, 2, 1, 4, 1, 2, 1, 1, 3, 2, 1, 3, 1, 1, 2, 4, 1, 2, 1 };
        internal static ReadOnlySpan<int> BarPattern => Pattern;
        public ReceiptBarcode()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(280, 42);
            BackColor = Color.White;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.None;
            int x = 8;
            int usableHeight = Math.Max(8, Height - 4);
            using var brush = new SolidBrush(ThemeTokens.Ink);
            for (int i = 0; i < Pattern.Length && x < Width - 8; i++)
            {
                int width = Pattern[i];
                if (i % 2 == 0) e.Graphics.FillRectangle(brush, x, 2, width, usableHeight);
                x += width + 1;
            }
        }
    }
}
