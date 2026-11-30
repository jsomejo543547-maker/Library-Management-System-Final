using System.ComponentModel;

using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Library_Management_System_v0._1.Controls
{
    public enum RoundedButtonVariant { Primary, Ghost, Danger, Sidebar, SidebarActive }

    [DesignerCategory("Code")]
    [ToolboxItem(true)]
    public class RoundedButton : Control
    {
        private bool _hovered;
        private bool _pressed;
        private RoundedButtonVariant _variant = RoundedButtonVariant.Primary;
        private VectorIcon _icon;
        private int _cornerRadius = 10;

        public RoundedButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
            BackColor = Color.Transparent;
            ForeColor = Color.White;
            Font = ThemeTokens.BodyFont(10F, FontStyle.Bold);
            Size = new Size(110, 42);
            Cursor = Cursors.Hand;
            TabStop = true;
            AccessibleRole = AccessibleRole.PushButton;
        }

        [Category("Appearance"), DefaultValue(RoundedButtonVariant.Primary)]
        public RoundedButtonVariant Variant
        {
            get => _variant;
            set { _variant = value; Invalidate(); }
        }

        [Category("Appearance"), DefaultValue(VectorIcon.None)]
        public VectorIcon Icon
        {
            get => _icon;
            set { _icon = value; Invalidate(); }
        }

        [Category("Appearance"), DefaultValue(10)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            float scale = DeviceDpi / 96f;
            var bounds = new RectangleF(scale, scale, Math.Max(0, Width - 2 * scale), Math.Max(0, Height - 2 * scale));
            using var path = DrawingHelpers.RoundedRectangle(bounds, CornerRadius * scale);
            Color fill = ResolveFill();
            Color text = ResolveText();
            if (Variant is not RoundedButtonVariant.Sidebar || _hovered || _pressed)
            {
                if (fill.A > 0)
                    using (var brush = new SolidBrush(fill)) g.FillPath(brush, path);
            }

            if (Variant == RoundedButtonVariant.Ghost)
            {
                using var border = new Pen(Enabled ? ThemeTokens.Maroon : ThemeTokens.Border, 1.5f * scale);
                g.DrawPath(border, path);
            }

            if (_icon != VectorIcon.None)
            {
                int iconSize = Math.Min(Scale(20), Math.Max(Scale(14), Height - Scale(22)));
                var iconBounds = new Rectangle(Scale(14), (Height - iconSize) / 2 + (_pressed ? Scale(1) : 0), iconSize, iconSize);
                VectorIconRenderer.Draw(g, _icon, iconBounds, text, 1.7f * scale);
                var textBounds = new Rectangle(iconBounds.Right + Scale(10), _pressed ? Scale(1) : 0,
                    Math.Max(0, Width - iconBounds.Right - Scale(14)), Height);
                TextRenderer.DrawText(g, Text, Font, textBounds, text,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
            else
            {
                var textBounds = ClientRectangle;
                if (_pressed) textBounds.Offset(0, Scale(1));
                TextRenderer.DrawText(g, Text, Font, textBounds, text,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }

            if (Focused && ShowFocusCues)
                DrawingHelpers.DrawFocusRing(g, ClientRectangle, CornerRadius);
        }

        private Color ResolveFill()
        {
            Color color = Variant switch
            {
                RoundedButtonVariant.Primary => _pressed ? ThemeTokens.MaroonDeep : _hovered ? ThemeTokens.MaroonHover : ThemeTokens.Maroon,
                RoundedButtonVariant.Ghost => _hovered ? ThemeTokens.Panel : Color.Transparent,
                RoundedButtonVariant.Danger => _hovered ? ThemeTokens.DangerHover : ThemeTokens.Danger,
                RoundedButtonVariant.SidebarActive => _hovered ? ThemeTokens.Secondary : ThemeTokens.Background,
                RoundedButtonVariant.Sidebar => _hovered ? Color.FromArgb(31, 255, 255, 255) : Color.Transparent,
                _ => ThemeTokens.Maroon
            };
            return Enabled ? color : ThemeTokens.Secondary;
        }

        private Color ResolveText()
        {
            Color color = Variant switch
            {
                RoundedButtonVariant.Primary or RoundedButtonVariant.Danger => Color.White,
                RoundedButtonVariant.Ghost => ThemeTokens.Maroon,
                RoundedButtonVariant.SidebarActive => ThemeTokens.Maroon,
                RoundedButtonVariant.Sidebar => ThemeTokens.Secondary,
                _ => ForeColor
            };
            return Enabled ? color : ThemeTokens.Muted;
        }

        private int Scale(int logical) => (int)Math.Round(logical * DeviceDpi / 96f);

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; _pressed = false; Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) { _pressed = true; Focus(); Invalidate(); } }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); _pressed = false; Invalidate(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }

        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }
        protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); Invalidate(); }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if ((e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter) && Enabled)
            {
                _pressed = true;
                Invalidate();
                e.Handled = true;
            }
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            if (_pressed && (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter))
            {
                _pressed = false;
                Invalidate();
                OnClick(EventArgs.Empty);
                e.Handled = true;
            }
        }
    }
}

