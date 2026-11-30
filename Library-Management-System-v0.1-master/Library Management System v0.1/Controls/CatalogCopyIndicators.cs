using System.ComponentModel;
using System.Drawing.Drawing2D;
namespace Library_Management_System_v0._1.Controls;

public class CatalogCopyIndicators : Control
{
    private int available=2,total=4;
    public CatalogCopyIndicators(){DoubleBuffered=true;SetStyle(ControlStyles.SupportsTransparentBackColor,true);BackColor=Color.Transparent;}
    [DefaultValue(2),Category("Data")]public int Available{get=>available;set{available=Math.Max(0,value);Invalidate();}}
    [DefaultValue(4),Category("Data")]public int Total{get=>total;set{total=Math.Max(0,value);Invalidate();}}
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
        if(total==0||total>10){TextRenderer.DrawText(e.Graphics,total==0?"No copies":$"{Math.Min(available,total):N0} of {total:N0} copies",Font,ClientRectangle,Color.FromArgb(128,0,32),TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);return;}
        float size=Math.Min(12F*DeviceDpi/96F,Height-3F);if(size<=0)return;
        using var pen=new Pen(Color.FromArgb(128,0,32),1.5F*DeviceDpi/96F);using var brush=new SolidBrush(pen.Color);
        for(int i=0;i<total;i++){var r=new RectangleF(2+i*(size+5F*DeviceDpi/96F),(Height-size)/2F,size,size);if(r.Right>Width)break;if(i<available)e.Graphics.FillEllipse(brush,r);e.Graphics.DrawEllipse(pen,r);}
    }
}
