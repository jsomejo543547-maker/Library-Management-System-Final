using System.ComponentModel;
namespace Library_Management_System_v0._1.Controls;
public partial class InventorySummaryPill : UserControl
{
    public InventorySummaryPill() => InitializeComponent();
    [Category("Appearance"), DefaultValue("Active titles")]
    public string Caption { get => lblCaption.Text; set => lblCaption.Text = value; }
    public void BindValue(long value)
    {
        lblValue.Text = value.ToString("N0");
        AccessibleName = $"{Caption}: {lblValue.Text}";
    }
}
