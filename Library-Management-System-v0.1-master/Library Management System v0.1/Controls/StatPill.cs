using System.ComponentModel;

namespace Library_Management_System_v0._1.Controls;

[ToolboxItem(true)]
public partial class StatPill : UserControl
{
    private int _count;
    public StatPill() => InitializeComponent();
    [Category("Data"), DefaultValue(0)]
    public int Count { get => _count; set { _count = value; countLabel.Text = value.ToString("N0"); } }
    [Category("Appearance"), DefaultValue("current loans")]
    public string Caption { get => captionLabel.Text; set => captionLabel.Text = value ?? ""; }
}
