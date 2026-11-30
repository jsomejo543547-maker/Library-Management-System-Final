using System.ComponentModel;
namespace Library_Management_System_v0._1.Controls;
public partial class DashboardQuickLink : UserControl
{
    public DashboardQuickLink() => InitializeComponent();
    [Category("Appearance"),DefaultValue("Quick access")]
    public string Caption { get=>lblTitle.Text;set=>lblTitle.Text=value; }
    [Category("Appearance"),DefaultValue("Open the existing screen")]
    public string Description { get=>lblDescription.Text;set=>lblDescription.Text=value; }
    [Category("Appearance"),DefaultValue(VectorIcon.Book)]
    public VectorIcon Icon { get=>linkIcon.Icon;set=>linkIcon.Icon=value; }
    private void Link_Click(object? sender,EventArgs e)=>OnClick(e);
    private void Link_MouseEnter(object? sender,EventArgs e)=>surface.FillColor=Color.FromArgb(243,230,213);
    private void Link_MouseLeave(object? sender,EventArgs e)
    {
        if(!ClientRectangle.Contains(PointToClient(Cursor.Position)))surface.FillColor=Color.FromArgb(255,249,242);
    }
    protected override void OnKeyDown(KeyEventArgs e) { base.OnKeyDown(e);if(e.KeyCode is Keys.Enter or Keys.Space){e.SuppressKeyPress=true;OnClick(EventArgs.Empty);} }
    protected override void OnGotFocus(EventArgs e){base.OnGotFocus(e);surface.BorderColor=Color.FromArgb(212,80,96);}
    protected override void OnLostFocus(EventArgs e){base.OnLostFocus(e);surface.BorderColor=Color.FromArgb(240,226,213);}
}
