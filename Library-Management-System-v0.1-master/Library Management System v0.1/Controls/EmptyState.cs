using System.ComponentModel;

namespace Library_Management_System_v0._1.Controls;

[ToolboxItem(true)]
public partial class EmptyState : UserControl
{
    public EmptyState() => InitializeComponent();
    [Category("Appearance"), DefaultValue("No current loans")]
    public string Title { get => titleLabel.Text; set => titleLabel.Text = value ?? ""; }
    [Category("Appearance"), DefaultValue("Books you borrow will show up here.")]
    public string Message { get => messageLabel.Text; set => messageLabel.Text = value ?? ""; }
}
