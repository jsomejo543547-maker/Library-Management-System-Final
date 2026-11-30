using System.ComponentModel;

using System.Drawing.Drawing2D;

namespace Library_Management_System_v0._1.Controls
{
    /// <summary>A themed rounded host for the native WinForms DateTimePicker.</summary>
    [DesignerCategory("Code")]
    [ToolboxItem(true)]
    public partial class RoundedDatePicker : UserControl
    {
        private bool _focused;

        public RoundedDatePicker()
        {
            InitializeComponent();
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = ThemeTokens.Background;
            Size = new Size(260, 46);
            LayoutPicker();
        }

        [Category("Behavior"), DefaultValue(typeof(DateTime), "01/01/2025"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime Value { get => innerPicker.Value; set => innerPicker.Value = value; }
        [Category("Behavior"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public DateTime MinDate { get => innerPicker.MinDate; set => innerPicker.MinDate = value; }
        [Category("Behavior"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public DateTime MaxDate { get => innerPicker.MaxDate; set => innerPicker.MaxDate = value; }
        [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public DateTimePickerFormat Format { get => innerPicker.Format; set => innerPicker.Format = value; }
        [Browsable(false)] public event EventHandler? ValueChanged
        {
            add => innerPicker.ValueChanged += value;
            remove => innerPicker.ValueChanged -= value;
        }

        public new bool Focus() => innerPicker.Focus();
        protected override void OnResize(EventArgs e) { base.OnResize(e); LayoutPicker(); }

        private void LayoutPicker()
        {
            if (innerPicker == null) return;
            innerPicker.Location = new Point(38, Math.Max(3, (Height - innerPicker.Height) / 2));
            innerPicker.Size = new Size(Math.Max(80, Width - 50), innerPicker.Height);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var bounds = new RectangleF(1.2f, 1.2f, Width - 2.4f, Height - 2.4f);
            using var path = DrawingHelpers.RoundedRectangle(bounds, 9);
            using (var fill = new SolidBrush(Color.White)) g.FillPath(fill, path);
            if (_focused)
            {
                using var glow = new Pen(Color.FromArgb(32, ThemeTokens.Maroon), 6f);
                g.DrawPath(glow, path);
            }
            using (var border = new Pen(_focused ? ThemeTokens.Maroon : ThemeTokens.Line, _focused ? 1.8f : 1.5f)) g.DrawPath(border, path);
            VectorIconRenderer.Draw(g, VectorIcon.Calendar, new Rectangle(11, (Height - 20) / 2, 20, 20), _focused ? ThemeTokens.Maroon : ThemeTokens.Muted, 1.7f);
        }

        private void innerPicker_Enter(object? sender, EventArgs e) { _focused = true; Invalidate(); }
        private void innerPicker_Leave(object? sender, EventArgs e) { _focused = false; Invalidate(); }
    }
}
