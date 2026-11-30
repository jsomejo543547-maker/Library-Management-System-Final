using System.ComponentModel;
namespace Library_Management_System_v0._1.Controls;

/// <summary>Designer-visible KPI with a bounded title/value/hint layout.</summary>
public partial class DashboardStatCard : UserControl
{
    private bool fitting;
    private Font? valueFont;
    public DashboardStatCard() => InitializeComponent();
    [Category("Appearance"), DefaultValue(VectorIcon.Book)]
    public VectorIcon Icon { get => metricIcon.Icon; set => metricIcon.Icon = value; }

    [Category("Appearance"), DefaultValue("Statistic")]
    public string Caption { get => lblCaption.Text; set => lblCaption.Text = value; }
    [Category("Appearance"), DefaultValue("Database-backed value")]
    public string HintText { get => lblHint.Text; set => lblHint.Text = value; }
    [Category("Appearance"), DefaultValue(typeof(Color), "128, 0, 32")]
    public Color ValueColor { get => lblValue.ForeColor; set => lblValue.ForeColor = value; }
    [Category("Appearance"), DefaultValue(typeof(Color), "243, 230, 213")]
    public Color SurfaceColor { get => surface.FillColor; set => surface.FillColor = value; }
    [Category("Appearance"), DefaultValue(typeof(Color), "227, 203, 184")]
    public Color OutlineColor { get => surface.BorderColor; set => surface.BorderColor = value; }
    [Category("Appearance"), DefaultValue(false)]
    public bool WarningAccent { get => warningAccent; set { warningAccent = value; warningStripe.Visible = value; } }
    private bool warningAccent;

    public void BindValue(long value)
    {
        lblValue.Text = value.ToString("N0");
        AccessibleName = $"{Caption}: {lblValue.Text}. {HintText}";
        FitValue();
    }
    public void ClearValue() { lblValue.Text = "—"; FitValue(); }
    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        if (lblValue is not null) FitValue();
    }
    private void FitValue()
    {
        if (fitting || lblValue.ClientSize.Width <= 0) return;
        fitting = true;
        try
        {
            float scale = Font.SizeInPoints / 10F;
            float size = 24F * scale;
            while (size > 9F * scale)
            {
                using var candidate = new Font("Georgia", size, FontStyle.Bold);
                var measured = TextRenderer.MeasureText(lblValue.Text, candidate, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                if (measured.Width <= lblValue.ClientSize.Width - 2 && measured.Height <= lblValue.ClientSize.Height) break;
                size -= 0.5F;
            }
            if (Math.Abs(lblValue.Font.SizeInPoints - size) < 0.1F) return;
            var previous = valueFont;
            valueFont = new Font("Georgia", size, FontStyle.Bold);
            lblValue.Font = valueFont;
            previous?.Dispose();
        }
        finally { fitting = false; }
    }
}
