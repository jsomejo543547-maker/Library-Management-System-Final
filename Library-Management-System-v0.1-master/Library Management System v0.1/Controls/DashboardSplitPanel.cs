using System.ComponentModel;
namespace Library_Management_System_v0._1.Controls;

/// <summary>Reflows two existing designer-defined sections; never constructs visual children.</summary>
public class DashboardSplitPanel : TableLayoutPanel
{
    private bool arranging;
    private bool? stacked;
    private int breakpoint=760;
    private float leftPercent=65F;
    public DashboardSplitPanel() { DoubleBuffered=true; }
    [Category("Layout"),DefaultValue(760)] public int Breakpoint { get=>breakpoint;set {breakpoint=Math.Max(1,value);stacked=null;PerformLayout();} }
    [Category("Layout"),DefaultValue(65F)] public float LeftPercent { get=>leftPercent;set {leftPercent=Math.Clamp(value,20F,80F);stacked=null;PerformLayout();} }
    protected override void OnLayout(LayoutEventArgs e)
    {
        if(!arranging&&Controls.Count==2&&Width>0)
        {
            bool next=Width<breakpoint*DeviceDpi/96F;
            if(stacked!=next)
            {
                arranging=true;SuspendLayout();
                try
                {
                    stacked=next;
                    var first=Controls[0];var second=Controls[1];
                    ColumnStyles.Clear();RowStyles.Clear();ColumnCount=next?1:2;RowCount=next?2:1;
                    ColumnStyles.Add(new ColumnStyle(SizeType.Percent,next?100F:leftPercent));
                    if(!next)ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100F-leftPercent));
                    RowStyles.Add(new RowStyle(SizeType.AutoSize));if(next)RowStyles.Add(new RowStyle(SizeType.AutoSize));
                    SetCellPosition(first,new TableLayoutPanelCellPosition(0,0));
                    SetCellPosition(second,new TableLayoutPanelCellPosition(next?0:1,next?1:0));
                    int gap=(int)Math.Round(16F*DeviceDpi/96F);
                    first.Margin=next?new Padding(0,0,0,gap):new Padding(0,0,gap,0);second.Margin=new Padding(0);
                }
                finally { ResumeLayout(true);arranging=false; }
            }
        }
        base.OnLayout(e);
    }
}
