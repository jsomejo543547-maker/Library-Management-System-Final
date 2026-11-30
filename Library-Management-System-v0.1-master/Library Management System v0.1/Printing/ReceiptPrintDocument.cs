using System.ComponentModel;
using System.Drawing.Printing;
using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Printing;

/// <summary>The same vector receipt is used by the preview and the selected printer.</summary>
internal sealed class ReceiptPrintDocument : PrintDocument
{
    private ReceiptRecordViewModel? receipt;
    private ReceiptPrintLayout? layout;
    private int nextItem;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal ReceiptRecordViewModel? Receipt { get; set; }
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal string LibraryName { get; set; } = "Student library";

    internal ReceiptPrintDocument()
    {
        DocumentName = "Borrowing receipt";
        OriginAtMargins = false;
        // Small receipt stock needs smaller margins than PrintDocument's one-inch default.
        // Paper size, orientation, color and hardware margins still come from the driver.
        DefaultPageSettings.Margins = new Margins(12, 12, 12, 12);
    }

    protected override void OnBeginPrint(PrintEventArgs e)
    {
        nextItem = 0;
        layout = null;
        receipt = Receipt ?? throw new BusinessRuleException("Select a borrowing record before printing.");
        DocumentName = $"Borrowing receipt BR-{receipt.BorrowID:D4}";
        base.OnBeginPrint(e);
    }

    protected override void OnPrintPage(PrintPageEventArgs e)
    {
        if (e.Graphics is not { } graphics || receipt is null)
            throw new BusinessRuleException("The receipt could not be prepared for printing.");

        RectangleF area = ReceiptPrintRenderer.GetPrintableBounds(e.MarginBounds, e.PageSettings.PrintableArea);
        float width = Math.Min(area.Width, ReceiptPrintRenderer.MaximumWidth);
        layout ??= ReceiptPrintRenderer.CreateLayout(graphics, receipt, LibraryName, width);
        if (Math.Abs(width - layout.Width) > 0.5F)
            throw new BusinessRuleException("Use the same paper size for every page of this receipt.");

        var state = graphics.Save();
        try
        {
            graphics.PageUnit = GraphicsUnit.Point;
            // Real printer graphics start at the hardware printable origin. The preview
            // controller starts at the physical page origin. Use physical-page coordinates
            // for both, so margins and centering agree even with asymmetric hardware margins.
            if (!PrintController.IsPreview)
                graphics.TranslateTransform(-e.PageSettings.HardMarginX * 0.72F, -e.PageSettings.HardMarginY * 0.72F);
            nextItem = ReceiptPrintRenderer.DrawPage(graphics, layout, area, nextItem, e.PageSettings.Color).NextItem;
            e.HasMorePages = nextItem < layout.Items.Count;
        }
        finally { graphics.Restore(state); }
        base.OnPrintPage(e);
    }

    protected override void OnEndPrint(PrintEventArgs e)
    {
        receipt = null;
        layout = null;
        nextItem = 0;
        base.OnEndPrint(e);
    }
}
