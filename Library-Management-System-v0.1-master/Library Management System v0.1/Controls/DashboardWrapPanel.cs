using System.ComponentModel;
namespace Library_Management_System_v0._1.Controls;

/// <summary>
/// FlowLayoutPanel that shares available width between its existing designer-defined children.
/// It runs the same layout in the Designer and at runtime; no controls are created or replaced.
/// </summary>
public class DashboardWrapPanel : FlowLayoutPanel
{
    private int minimumItemWidth = 170;
    private int maximumColumns = 5;
    private bool arranging;
    [Category("Layout"), DefaultValue(170)]
    public int MinimumItemWidth { get => minimumItemWidth; set { minimumItemWidth = Math.Max(1, value); PerformLayout(); } }
    [Category("Layout"), DefaultValue(5)]
    public int MaximumColumns { get => maximumColumns; set { maximumColumns = Math.Max(1, value); PerformLayout(); } }
    private int ColumnsFor(int innerWidth)
    {
        int margin = Controls.Cast<Control>().Select(control => control.Margin.Horizontal).DefaultIfEmpty(0).Max();
        int scaledMinimum = Math.Max((int)Math.Ceiling(MinimumItemWidth * (DeviceDpi / 96F)),
            Controls.Cast<Control>().Select(control => control.MinimumSize.Width).DefaultIfEmpty(1).Max());
        return Math.Max(1, Math.Min(Math.Min(MaximumColumns, Controls.Count), innerWidth / Math.Max(1, scaledMinimum + margin)));
    }
    public override Size GetPreferredSize(Size proposedSize)
    {
        if (Controls.Count == 0) return base.GetPreferredSize(proposedSize);
        int width = proposedSize.Width > 0 && proposedSize.Width < int.MaxValue ? proposedSize.Width : Width;
        int columns = ColumnsFor(Math.Max(1, width - Padding.Horizontal));
        int rows = (Controls.Count + columns - 1) / columns;
        int rowHeight = Controls.Cast<Control>().Select(control => control.Height + control.Margin.Vertical).Max();
        return new Size(width, rows * rowHeight + Padding.Vertical);
    }
    protected override void OnLayout(LayoutEventArgs e)
    {
        if (!arranging && Controls.Count > 0 && ClientSize.Width > Padding.Horizontal)
        {
            arranging = true;
            try
            {
                int innerWidth = ClientSize.Width - Padding.Horizontal;
                int columns = ColumnsFor(innerWidth);
                foreach (Control control in Controls)
                {
                    int width = Math.Max(control.MinimumSize.Width, innerWidth / columns - control.Margin.Horizontal);
                    if (control.Width != width) control.Width = width;
                }
            }
            finally { arranging = false; }
        }
        base.OnLayout(e);
    }
}
