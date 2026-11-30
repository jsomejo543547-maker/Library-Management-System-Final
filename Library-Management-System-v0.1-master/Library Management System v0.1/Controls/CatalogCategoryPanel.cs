namespace Library_Management_System_v0._1.Controls;

/// <summary>Measures wrapping data-bound chips, reserving at most three rows before scrolling.</summary>
public class CatalogCategoryPanel : CatalogFlowPanel
{
    public override Size GetPreferredSize(Size proposedSize)
    {
        int width = proposedSize.Width > 0 && proposedSize.Width < 32767 ? proposedSize.Width : Width;
        width = Math.Max(1, width);
        int available = Math.Max(1, width - Padding.Horizontal - SystemInformation.VerticalScrollBarWidth);
        int used = 0, rowHeight = 0, height = Padding.Vertical;
        foreach (Control chip in Controls)
        {
            if (!chip.Visible) continue;
            int chipWidth = chip.Width + chip.Margin.Horizontal;
            int chipHeight = chip.Height + chip.Margin.Vertical;
            if (used > 0 && used + chipWidth > available) { height += rowHeight; used = 0; rowHeight = 0; }
            used += chipWidth;
            rowHeight = Math.Max(rowHeight, chipHeight);
        }
        height += rowHeight;
        int row = (int)Math.Ceiling(42F * DeviceDpi / 96F);
        return new Size(width, Math.Clamp(height, row, row * 3));
    }
}
