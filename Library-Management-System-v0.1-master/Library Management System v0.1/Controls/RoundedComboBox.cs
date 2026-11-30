using System.ComponentModel;

using System.Drawing.Drawing2D;

namespace Library_Management_System_v0._1.Controls
{
    /// <summary>A borderless native ComboBox hosted in a themed rounded field.</summary>
    [DesignerCategory("Code")]
    [ToolboxItem(true)]
    public partial class RoundedComboBox : UserControl
    {
        private VectorIcon _icon;
        private bool _focused;

        public RoundedComboBox()
        {
            InitializeComponent();
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = ThemeTokens.Background;
            Size = new Size(280, 46);
            LayoutComboBox();
        }

        [Category("Appearance"), DefaultValue(VectorIcon.None)]
        public VectorIcon Icon { get => _icon; set { _icon = value; LayoutComboBox(); Invalidate(); } }
        [Category("Appearance"), DefaultValue(9)]
        public int CornerRadius { get; set; } = 9;
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public object? DataSource { get => innerComboBox.DataSource; set => innerComboBox.DataSource = value; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public string DisplayMember { get => innerComboBox.DisplayMember; set => innerComboBox.DisplayMember = value; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public string ValueMember { get => innerComboBox.ValueMember; set => innerComboBox.ValueMember = value; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public object? SelectedValue { get => innerComboBox.SelectedValue; set { if(value is null) innerComboBox.SelectedIndex=-1; else innerComboBox.SelectedValue=value; } }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public object? SelectedItem => innerComboBox.SelectedItem;
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public int SelectedIndex { get => innerComboBox.SelectedIndex; set => innerComboBox.SelectedIndex = value; }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)] public ComboBox.ObjectCollection Items => innerComboBox.Items;
        public event EventHandler? SelectedIndexChanged
        {
            add => innerComboBox.SelectedIndexChanged += value;
            remove => innerComboBox.SelectedIndexChanged -= value;
        }

        public new bool Focus() => innerComboBox.Focus();

        protected override void OnResize(EventArgs e) { base.OnResize(e); LayoutComboBox(); }
        private void LayoutComboBox()
        {
            if (innerComboBox == null) return;
            int left = _icon == VectorIcon.None ? 12 : 40;
            innerComboBox.Location = new Point(left, Math.Max(3, (Height - innerComboBox.PreferredHeight) / 2));
            innerComboBox.Size = new Size(Math.Max(30, Width - left - 25), innerComboBox.PreferredHeight + 2);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var bounds = new RectangleF(1.2f, 1.2f, Width - 2.4f, Height - 2.4f);
            using var path = DrawingHelpers.RoundedRectangle(bounds, CornerRadius);
            using (var fill = new SolidBrush(Color.White)) g.FillPath(fill, path);
            if (_focused)
            {
                using var glow = new Pen(Color.FromArgb(32, ThemeTokens.Maroon), 6f);
                g.DrawPath(glow, path);
            }
            using (var border = new Pen(_focused ? ThemeTokens.Maroon : ThemeTokens.Line, _focused ? 1.8f : 1.5f)) g.DrawPath(border, path);
            if (_icon != VectorIcon.None)
                VectorIconRenderer.Draw(g, _icon, new Rectangle(12, (Height - 20) / 2, 20, 20), _focused ? ThemeTokens.Maroon : ThemeTokens.Muted, 1.7f);
        }

        private void innerComboBox_Enter(object? sender, EventArgs e) { _focused = true; Invalidate(); }
        private void innerComboBox_Leave(object? sender, EventArgs e) { _focused = false; Invalidate(); }
    }
}
