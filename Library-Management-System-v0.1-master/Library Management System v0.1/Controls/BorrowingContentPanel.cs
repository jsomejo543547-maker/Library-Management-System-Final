namespace Library_Management_System_v0._1.Controls;

/// <summary>
/// Guna surface whose preferred height includes its designer-defined, top-docked content.
/// This lets ordinary TableLayoutPanel/AutoScroll containers measure wrapped loan details.
/// </summary>
public class BorrowingContentPanel : Guna.UI2.WinForms.Guna2Panel
{
    public override Size GetPreferredSize(Size proposedSize)
    {
        if (!AutoSize) return base.GetPreferredSize(proposedSize);
        int width = proposedSize.Width > 0 && proposedSize.Width < 32767 ? proposedSize.Width : Width;
        width = Math.Max(MinimumSize.Width, Math.Max(Padding.Horizontal + 1, width));
        int contentWidth = Math.Max(1, width - Padding.Horizontal);
        int height = Padding.Vertical;
        foreach (Control child in Controls)
        {
            if (!child.Visible) continue;
            height += child.GetPreferredSize(new Size(contentWidth, 0)).Height;
        }
        return new Size(width, Math.Max(MinimumSize.Height, height));
    }
}
