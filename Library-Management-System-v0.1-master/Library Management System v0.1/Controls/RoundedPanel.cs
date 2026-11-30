using System.ComponentModel;

using System.Drawing.Drawing2D;

namespace Library_Management_System_v0._1.Controls
{
    [DesignerCategory("Code")]
    [ToolboxItem(true)]
    public class RoundedPanel : Panel
    {
        private Color _fillColor = ThemeTokens.Panel;
        private Color _borderColor = ThemeTokens.Border;
        private float _borderWidth = 1f;
        private int _radius = 12;

        public RoundedPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            DoubleBuffered = true;
            BackColor = ThemeTokens.Background;
        }

        [Category("Appearance"), DefaultValue(typeof(Color), "#F3E6D5")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color FillColor
        {
            get => _fillColor;
            set { _fillColor = value; Invalidate(); }
        }

        [Category("Appearance"), DefaultValue(typeof(Color), "#E3CBB8")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        [Category("Appearance"), DefaultValue(1f)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public float BorderWidth
        {
            get => _borderWidth;
            set { _borderWidth = Math.Max(0f, value); Invalidate(); }
        }

        [Category("Appearance"), DefaultValue(12)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int Radius
        {
            get => _radius;
            set { _radius = Math.Max(0, value); Invalidate(); }
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            BackColor = Parent?.BackColor ?? ThemeTokens.Background;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width <= 1 || Height <= 1) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float scale = DeviceDpi / 96f;
            float borderWidth = _borderWidth * scale;
            RectangleF bounds = new(
                0.5f * scale + borderWidth / 2f,
                0.5f * scale + borderWidth / 2f,
                Math.Max(0f, Width - scale - borderWidth),
                Math.Max(0f, Height - scale - borderWidth));
            using var path = DrawingHelpers.RoundedRectangle(bounds, _radius * scale);
            using (var fill = new SolidBrush(_fillColor)) g.FillPath(fill, path);
            if (borderWidth > 0f)
                using (var border = new Pen(_borderColor, borderWidth)) g.DrawPath(border, path);
        }
    }
}
