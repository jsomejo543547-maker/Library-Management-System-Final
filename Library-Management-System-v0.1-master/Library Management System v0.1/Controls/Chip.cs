using System.ComponentModel;

using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Library_Management_System_v0._1.Controls
{
    [DesignerCategory("Code")]
    [ToolboxItem(true)]
    public class Chip : Control
    {
        private bool _active;
        private bool _hovered;

        public Chip()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
            Size = new Size(74, 34);
            Font = ThemeTokens.BodyFont(9.5f, FontStyle.Bold);
            ForeColor = ThemeTokens.MaroonDeep;
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            TabStop = true;
            AccessibleRole = AccessibleRole.PushButton;
        }

        [Category("Appearance"), DefaultValue(false)]
        public bool Active
        {
            get => _active;
            set { _active = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            var rect = new RectangleF(1, 1, Width - 2, Height - 2);
            using var path = DrawingHelpers.RoundedRectangle(rect, Height / 2f);
            Color fill = _active ? ThemeTokens.Maroon : Color.White;
            if (_hovered && !_active) fill = ThemeTokens.Cream;
            using (var brush = new SolidBrush(fill)) g.FillPath(brush, path);
            using (var pen = new Pen(_active ? ThemeTokens.Maroon : _hovered ? ThemeTokens.Maroon : ThemeTokens.Line, 1.2f)) g.DrawPath(pen, path);
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, _active ? Color.White : ThemeTokens.MaroonDeep,
                TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            if (Focused && ShowFocusCues) DrawingHelpers.DrawFocusRing(g, ClientRectangle, Height / 2f);
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; Invalidate(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            if (Enabled && (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)) { OnClick(EventArgs.Empty); e.Handled = true; }
        }
    }
}
