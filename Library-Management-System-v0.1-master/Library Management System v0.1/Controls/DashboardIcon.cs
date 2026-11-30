using System.ComponentModel;
namespace Library_Management_System_v0._1.Controls;

public class DashboardIcon : Control
{
    private VectorIcon icon = VectorIcon.Book;
    public DashboardIcon() { DoubleBuffered = true; SetStyle(ControlStyles.SupportsTransparentBackColor, true); BackColor = Color.Transparent; Size = new Size(26,26); TabStop = false; }
    [Category("Appearance"), DefaultValue(VectorIcon.Book)]
    public VectorIcon Icon { get => icon; set { if(icon != value) { icon = value; Invalidate(); } } }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        int side = Math.Max(0,Math.Min(Width,Height)-6);
        VectorIconRenderer.Draw(e.Graphics,icon,new Rectangle((Width-side)/2,(Height-side)/2,side,side),ForeColor,Math.Max(1.6F,DeviceDpi/60F));
    }
}
