using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Library_Management_System_v0._1.Controls
{
    [DesignerCategory("Code")]
    [ToolboxItem(true)]
    public partial class RoundedTextBox : UserControl
    {
        private VectorIcon _icon;
        private bool _showPasswordToggle;
        private bool _focused;
        private bool _hovered;
        private bool _eyeHovered;
        private string _placeholderText = string.Empty;
        private int _cornerRadius = 9;

        public event EventHandler? PasswordToggleClicked;

        public RoundedTextBox()
        {
            Font = ThemeTokens.BodyFont(10F);
            InitializeComponent();
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = ThemeTokens.Background;
            Size = new Size(370, 44);
            TabStop = false;
            LayoutTextBox();
        }

        [Browsable(true), Category("Appearance"), Bindable(true), AllowNull]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override string Text
        {
            get => innerTextBox?.Text ?? string.Empty;
            set
            {
                if (innerTextBox != null) innerTextBox.Text = value ?? string.Empty;
                else base.Text = value;
            }
        }

        [Category("Appearance"), DefaultValue("")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string PlaceholderText
        {
            get => _placeholderText;
            set
            {
                _placeholderText = value ?? string.Empty;
                if (innerTextBox != null) innerTextBox.Placeholder = _placeholderText;
                Invalidate();
                innerTextBox?.Invalidate();
            }
        }

        [Category("Appearance"), DefaultValue(VectorIcon.None)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public VectorIcon Icon
        {
            get => _icon;
            set { _icon = value; LayoutTextBox(); Invalidate(); }
        }

        [Category("Appearance"), DefaultValue(VectorIcon.None)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public VectorIcon IconKind
        {
            get => Icon;
            set => Icon = value;
        }

        [Category("Behavior"), DefaultValue(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool UseSystemPasswordChar
        {
            get => innerTextBox?.UseSystemPasswordChar ?? false;
            set { if (innerTextBox != null) innerTextBox.UseSystemPasswordChar = value; Invalidate(); }
        }

        [Category("Behavior"), DefaultValue(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool ShowPasswordToggle
        {
            get => _showPasswordToggle;
            set { _showPasswordToggle = value; LayoutTextBox(); Invalidate(); }
        }

        [Category("Appearance"), DefaultValue(9)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        public void Clear() => innerTextBox.Clear();

        public new bool Focus() => innerTextBox.Focus();

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutTextBox();
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            LayoutTextBox();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (innerTextBox != null) innerTextBox.Font = Font;
            LayoutTextBox();
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            if (innerTextBox != null) innerTextBox.Enabled = Enabled;
            Invalidate();
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            // Keep the background selected in Designer. During reparenting the
            // incomplete layout tree can still expose SystemColors.Control.
            Invalidate();
        }

        private void LayoutTextBox()
        {
            if (innerTextBox == null) return;
            int left = _icon == VectorIcon.None ? Scale(13) : Scale(40);
            int right = _showPasswordToggle ? Scale(48) : Scale(13);
            int textHeight = innerTextBox.PreferredHeight;
            innerTextBox.Location = new Point(left, Math.Max(0, (Height - textHeight) / 2));
            innerTextBox.Size = new Size(Math.Max(24, Width - left - right), textHeight);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            float scale = DeviceDpi / 96f;
            var bounds = new RectangleF(1.5f * scale, 1.5f * scale,
                Math.Max(0, Width - 3f * scale), Math.Max(0, Height - 3f * scale));
            using var path = DrawingHelpers.RoundedRectangle(bounds, _cornerRadius * scale);
            using (var fill = new SolidBrush(Color.White)) g.FillPath(fill, path);

            if (_focused)
            {
                using var glow = new Pen(Color.FromArgb(31, ThemeTokens.Maroon), 4f * scale);
                g.DrawPath(glow, path);
            }

            Color borderColor = _focused ? ThemeTokens.Maroon : _hovered ? ThemeTokens.BorderHover : ThemeTokens.Border;
            using (var border = new Pen(borderColor, 1.5f * scale)) g.DrawPath(border, path);

            if (_icon != VectorIcon.None)
            {
                int iconSize = Math.Max(16, (int)Math.Round(19 * scale));
                int x = (int)Math.Round(13 * scale);
                VectorIconRenderer.Draw(g, _icon, new Rectangle(x, (Height - iconSize) / 2, iconSize, iconSize),
                    _focused ? ThemeTokens.Maroon : ThemeTokens.Muted, 1.7f * scale);
            }

            if (_showPasswordToggle)
            {
                int iconSize = Math.Max(16, (int)Math.Round(19 * scale));
                var eye = new Rectangle(Width - (int)Math.Round(12 * scale) - iconSize,
                    (Height - iconSize) / 2, iconSize, iconSize);
                Color eyeColor = _eyeHovered ? ThemeTokens.Maroon : ThemeTokens.Muted;
                VectorIconRenderer.Draw(g, VectorIcon.Eye, eye, eyeColor, 1.7f * scale);
                if (!UseSystemPasswordChar)
                {
                    using var slash = new Pen(eyeColor, 1.5f * scale);
                    g.DrawLine(slash, eye.Left + Scale(2), eye.Bottom - Scale(1), eye.Right - Scale(1), eye.Top + Scale(1));
                }
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            UpdateHoverFromPointer();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            UpdateEyeHover(e.Location);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (_showPasswordToggle && e.Button == MouseButtons.Left && IsOverEye(e.Location))
            {
                PasswordToggleClicked?.Invoke(this, EventArgs.Empty);
                return;
            }
            innerTextBox.Focus();
        }

        private bool IsOverEye(Point point) => _showPasswordToggle && point.X >= Width - Scale(36);

        private void UpdateEyeHover(Point point)
        {
            bool overEye = IsOverEye(point);
            if (overEye == _eyeHovered) return;
            _eyeHovered = overEye;
            Invalidate();
        }

        private void UpdateHoverFromPointer()
        {
            _hovered = ClientRectangle.Contains(PointToClient(Cursor.Position));
            if (!_hovered) _eyeHovered = false;
            Invalidate();
        }

        private int Scale(int logical) => (int)Math.Round(logical * DeviceDpi / 96f);

        private void innerTextBox_Enter(object? sender, EventArgs e)
        {
            _focused = true;
            innerTextBox.Invalidate();
            Invalidate();
        }

        private void innerTextBox_Leave(object? sender, EventArgs e)
        {
            _focused = false;
            innerTextBox.Invalidate();
            Invalidate();
        }

        private void innerTextBox_MouseEnter(object? sender, EventArgs e)
        {
            _hovered = true;
            Invalidate();
        }

        private void innerTextBox_MouseLeave(object? sender, EventArgs e) => UpdateHoverFromPointer();

        private void innerTextBox_TextChanged(object? sender, EventArgs e)
        {
            OnTextChanged(e);
            Invalidate();
        }

        private void innerTextBox_KeyDown(object? sender, KeyEventArgs e) => OnKeyDown(e);

        /// <summary>TextBox with a custom-color placeholder drawn after native painting.</summary>
        private sealed class PlaceholderTextBox : TextBox
        {
            private const int WmPaint = 0x000F;
            public string Placeholder = string.Empty;
            public Color HintColor = ThemeTokens.Placeholder;

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);
                if (m.Msg != WmPaint || Focused || TextLength != 0 || string.IsNullOrEmpty(Placeholder) || !IsHandleCreated)
                    return;

                using Graphics graphics = Graphics.FromHwnd(Handle);
                graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                TextRenderer.DrawText(graphics, Placeholder, Font, ClientRectangle, HintColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                    TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            }
        }
    }
}
