using System.ComponentModel;
namespace Library_Management_System_v0._1.Controls;

public class DashboardNavButton : Guna.UI2.WinForms.Guna2Button
{
    private VectorIcon icon = VectorIcon.Home;
    [Category("Appearance"), DefaultValue(VectorIcon.Home)]
    public VectorIcon Icon { get => icon; set { icon=value; Invalidate(); } }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        float scale=DeviceDpi/96F;
        VectorIconRenderer.Draw(e.Graphics,icon,new Rectangle((int)(13*scale),(Height-(int)(20*scale))/2,(int)(20*scale),(int)(20*scale)),Enabled?ForeColor:DisabledState.ForeColor,1.7F*scale);
    }
}
