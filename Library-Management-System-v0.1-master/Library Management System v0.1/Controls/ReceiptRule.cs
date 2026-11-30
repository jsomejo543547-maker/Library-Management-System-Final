using System.ComponentModel;

using System.Drawing.Drawing2D;

namespace Library_Management_System_v0._1.Controls
{
    [DesignerCategory("Code")]
    [ToolboxItem(true)]
    public class ReceiptRule : Control
    {
        public ReceiptRule()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Height = 8;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using var pen = new Pen(ThemeTokens.Line, 1.5f) { DashStyle = DashStyle.Dash };
            e.Graphics.DrawLine(pen, 0, Height / 2f, Width, Height / 2f);
        }
    }
}
