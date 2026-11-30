using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Printing;

internal enum ReceiptPrintItemKind { Row, Caption, Due, Rule, Barcode, Space, Footer }
internal sealed record ReceiptPrintItem(ReceiptPrintItemKind Kind, string Caption, string Text, float Height, bool KeepWithNext = false);
internal sealed record ReceiptPrintLayout(float Width, float Padding, float LabelWidth, bool Stacked,
    IReadOnlyList<string> Heading, IReadOnlyList<string> Subtitle, IReadOnlyList<string> Continuation,
    IReadOnlyList<ReceiptPrintItem> Items);
internal readonly record struct ReceiptPrintPage(int NextItem, RectangleF CardBounds);

/// <summary>Measures and draws in physical points; no screenshot scaling or screen-DPI dependency.</summary>
internal static class ReceiptPrintRenderer
{
    internal const float MaximumWidth = 80F * 72F / 25.4F;

    private sealed class Fonts : IDisposable
    {
        internal readonly Font Heading = ThemeTokens.HeadingFont(15);
        internal readonly Font Body = ThemeTokens.BodyFont(9);
        internal readonly Font Bold = ThemeTokens.BodyFont(9, FontStyle.Bold);
        internal readonly Font Small = ThemeTokens.BodyFont(8);
        public void Dispose() { Heading.Dispose(); Body.Dispose(); Bold.Dispose(); Small.Dispose(); }
    }

    // Both input rectangles are physical-page coordinates in hundredths of an inch.
    internal static RectangleF GetPrintableBounds(Rectangle margins, RectangleF hardwareArea)
    {
        RectangleF bounds = RectangleF.Intersect(margins, hardwareArea);
        bounds = new RectangleF(bounds.X * 0.72F, bounds.Y * 0.72F, bounds.Width * 0.72F, bounds.Height * 0.72F);
        bounds.Inflate(-0.5F, -0.5F); // Keep the card's outline inside the printable region.
        if (bounds.Width < 100 || bounds.Height < 100)
            throw new BusinessRuleException("The printable area is too small for a readable receipt. Choose wider or longer paper, or reduce the printer margins.");
        return bounds;
    }

    internal static ReceiptPrintLayout CreateLayout(Graphics graphics, ReceiptRecordViewModel receipt, string libraryName, float width)
    {
        if (width < 100) throw new BusinessRuleException("The printable receipt width is too small.");
        var state = graphics.Save();
        try
        {
            graphics.PageUnit = GraphicsUnit.Point;
            using var fonts = new Fonts();
            float padding = width < 180 ? 9 : 12;
            float innerWidth = width - padding * 2;
            bool stacked = width < 180;
            float labelWidth = innerWidth * 0.48F;
            float rowHeight = LineHeight(graphics, fonts.Bold);
            float smallHeight = LineHeight(graphics, fonts.Small);
            var items = new List<ReceiptPrintItem>();
            items.Add(new(ReceiptPrintItemKind.Rule, "", "", 7, true));
            AddRow("Receipt no.", $"BR-{receipt.BorrowID:D4}");
            items.Add(new(ReceiptPrintItemKind.Rule, "", "", 7, true));
            AddRow("Student", receipt.StudentName);
            AddRow("Book", receipt.Title);
            AddRow("Borrowed", Date(receipt.BorrowDate));
            AddRow("Return by", Date(receipt.DueDate), due: true);
            items.Add(new(ReceiptPrintItemKind.Space, "", "", 7));
            items.Add(new(ReceiptPrintItemKind.Barcode, "", "", 26));
            items.Add(new(ReceiptPrintItemKind.Space, "", "", 25, true));
            foreach (string line in Wrap(graphics, "Please return the book on or before the due date.", fonts.Small, innerWidth))
                items.Add(new(ReceiptPrintItemKind.Footer, "", line, smallHeight));

            return new(width, padding, labelWidth, stacked,
                Wrap(graphics, Value(libraryName), fonts.Heading, innerWidth),
                Wrap(graphics, "Borrowing receipt", fonts.Body, innerWidth),
                Wrap(graphics, $"BR-{receipt.BorrowID:D4} (continued)", fonts.Small, innerWidth), items);

            void AddRow(string caption, string text, bool due = false)
            {
                var kind = due ? ReceiptPrintItemKind.Due : ReceiptPrintItemKind.Row;
                float valueWidth = stacked ? innerWidth - (due ? 8 : 0) : innerWidth - labelWidth - 4 - (due ? 4 : 0);
                var lines = Wrap(graphics, Value(text), fonts.Bold, valueWidth);
                if (stacked)
                    items.Add(new(due ? kind : ReceiptPrintItemKind.Caption, caption, "", smallHeight + (due ? 3 : 0), true));
                for (int i = 0; i < lines.Count; i++)
                    items.Add(new(kind, !stacked && i == 0 ? caption : "", lines[i],
                        rowHeight + (due ? 3 : 0) + (i == lines.Count - 1 ? 3 : 0)));
            }
        }
        finally { graphics.Restore(state); }
    }

    internal static ReceiptPrintPage DrawPage(Graphics graphics, ReceiptPrintLayout layout, RectangleF area, int start, bool color)
    {
        var state = graphics.Save();
        try
        {
            graphics.PageUnit = GraphicsUnit.Point;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = color ? TextRenderingHint.AntiAliasGridFit : TextRenderingHint.SingleBitPerPixelGridFit;
            using var fonts = new Fonts();
            Color primary = color ? ThemeTokens.Maroon : Color.Black;
            Color muted = color ? ThemeTokens.Muted : Color.Black;
            Color ink = color ? ThemeTokens.Ink : Color.Black;
            using var primaryBrush = new SolidBrush(primary);
            using var mutedBrush = new SolidBrush(muted);
            using var inkBrush = new SolidBrush(ink);
            using var linePen = new Pen(color ? ThemeTokens.Line : Color.Black, 0.6F);
            using var format = new StringFormat(StringFormat.GenericTypographic) { FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.MeasureTrailingSpaces };
            float headingHeight = LineHeight(graphics, fonts.Heading);
            float bodyHeight = LineHeight(graphics, fonts.Body);
            float smallHeight = LineHeight(graphics, fonts.Small);
            float headerHeight = 12 + layout.Heading.Count * headingHeight + layout.Subtitle.Count * bodyHeight + 4;
            if (start > 0) headerHeight += layout.Continuation.Count * smallHeight;
            float bodySpace = area.Height - headerHeight - layout.Padding;
            // Validate up front so short paper cannot enter a no-progress pagination loop.
            float required = layout.Items.Select((item, i) => item.Height + (item.KeepWithNext && i + 1 < layout.Items.Count ? layout.Items[i + 1].Height : 0)).Max();
            float continuationHeader = headerHeight + (start == 0 ? layout.Continuation.Count * smallHeight : 0);
            if (area.Height - continuationHeader - layout.Padding < required)
                throw new BusinessRuleException("The selected paper is too short for this receipt. Choose a longer paper size or reduce the printer margins.");

            while (start < layout.Items.Count && layout.Items[start].Kind == ReceiptPrintItemKind.Space) start++;
            int end = start;
            float used = 0;
            while (end < layout.Items.Count && used + layout.Items[end].Height <= bodySpace)
                used += layout.Items[end++].Height;
            while (end > start && layout.Items[end - 1].KeepWithNext) used -= layout.Items[--end].Height;
            if (end == start) throw new BusinessRuleException("The receipt cannot fit the selected printable area.");

            float height = Math.Min(area.Height, Math.Max(250, headerHeight + used + layout.Padding));
            var card = new RectangleF(area.X + (area.Width - layout.Width) / 2, area.Y, layout.Width, height);
            using var cardPath = DrawingHelpers.RoundedRectangle(card, 5);
            graphics.FillPath(Brushes.White, cardPath);
            graphics.DrawPath(linePen, cardPath);
            var clip = graphics.Save();
            graphics.SetClip(cardPath, CombineMode.Intersect);
            graphics.FillRectangle(primaryBrush, card.X, card.Y, card.Width, 5);
            graphics.Restore(clip);

            float x = card.X + layout.Padding;
            float width = card.Width - layout.Padding * 2;
            float y = card.Y + 12;
            foreach (string text in layout.Heading) Text(text, fonts.Heading, primaryBrush, x, y, width, headingHeight);
            foreach (string text in layout.Subtitle) Text(text, fonts.Body, mutedBrush, x, y, width, bodyHeight);
            if (start > 0) foreach (string text in layout.Continuation) Text(text, fonts.Small, mutedBrush, x, y, width, smallHeight);
            y += 4;
            bool footerGapAdded = false;
            for (int i = start; i < end; i++)
            {
                ReceiptPrintItem item = layout.Items[i];
                if (item.Kind == ReceiptPrintItemKind.Footer && !footerGapAdded)
                {
                    y += height - (headerHeight + used + layout.Padding);
                    footerGapAdded = true;
                }
                if (item.Kind == ReceiptPrintItemKind.Due && (i == start || layout.Items[i - 1].Kind != ReceiptPrintItemKind.Due))
                {
                    float dueHeight = 0;
                    for (int j = i; j < end && layout.Items[j].Kind == ReceiptPrintItemKind.Due; j++) dueHeight += layout.Items[j].Height;
                    using var duePath = DrawingHelpers.RoundedRectangle(new RectangleF(x - 3, y, width + 6, dueHeight), 4);
                    using var dueFill = new SolidBrush(color ? ThemeTokens.SelectedRow : Color.White);
                    graphics.FillPath(dueFill, duePath);
                    if (!color) graphics.DrawPath(linePen, duePath);
                }
                switch (item.Kind)
                {
                    case ReceiptPrintItemKind.Rule:
                        using (var rule = new Pen(color ? ThemeTokens.Line : Color.Black, 0.6F) { DashStyle = DashStyle.Dash })
                            graphics.DrawLine(rule, x, y + item.Height / 2, x + width, y + item.Height / 2);
                        break;
                    case ReceiptPrintItemKind.Barcode:
                        DrawBarcode(graphics, new RectangleF(x + 3, y, Math.Min(110, width - 6), item.Height - 3), inkBrush);
                        break;
                    case ReceiptPrintItemKind.Footer:
                        format.Alignment = StringAlignment.Center;
                        graphics.DrawString(item.Text, fonts.Small, mutedBrush, new RectangleF(x, y, width, item.Height), format);
                        break;
                    case ReceiptPrintItemKind.Row:
                    case ReceiptPrintItemKind.Caption:
                    case ReceiptPrintItemKind.Due:
                        bool due = item.Kind == ReceiptPrintItemKind.Due;
                        format.Alignment = StringAlignment.Near;
                        if (item.Caption.Length > 0)
                            graphics.DrawString(item.Caption, due ? fonts.Bold : layout.Stacked ? fonts.Small : fonts.Body,
                                due ? primaryBrush : mutedBrush, new RectangleF(x + (due ? 1 : 0), y + (due ? 2 : 0),
                                layout.Stacked ? width - 4 : layout.LabelWidth, item.Height), format);
                        format.Alignment = layout.Stacked ? StringAlignment.Near : StringAlignment.Far;
                        float valueX = layout.Stacked ? x + (due ? 1 : 0) : x + layout.LabelWidth + 4;
                        graphics.DrawString(item.Text, fonts.Bold, due ? primaryBrush : inkBrush,
                            new RectangleF(valueX, y + (due ? 2 : 0), x + width - (due ? 1 : 0) - valueX, item.Height), format);
                        break;
                }
                y += item.Height;
            }
            return new(end, card);

            void Text(string text, Font font, Brush brush, float left, float top, float textWidth, float lineHeight)
            {
                graphics.DrawString(text, font, brush, new RectangleF(left, top, textWidth, lineHeight), format);
                y += lineHeight;
            }
        }
        finally { graphics.Restore(state); }
    }

    private static void DrawBarcode(Graphics graphics, RectangleF bounds, Brush brush)
    {
        // Keep the existing decorative bars; this is not a new barcode/scanning feature.
        float units = 0;
        foreach (int part in ReceiptBarcode.BarPattern) units += part + 1;
        float module = bounds.Width / units, x = bounds.X;
        var state = graphics.Save();
        graphics.SmoothingMode = SmoothingMode.None;
        int index = 0;
        foreach (int part in ReceiptBarcode.BarPattern)
        {
            if (index++ % 2 == 0) graphics.FillRectangle(brush, x, bounds.Y, part * module, bounds.Height);
            x += (part + 1) * module;
        }
        graphics.Restore(state);
    }

    private static float LineHeight(Graphics graphics, Font font) => (float)Math.Ceiling(font.GetHeight(graphics)) + 2;
    private static string Value(string? value) => string.IsNullOrWhiteSpace(value) ? "-" : value.Trim();
    private static string Date(DateTime value) => value == DateTime.MinValue ? "-" : value.ToString("MMM d, yyyy");

    private static IReadOnlyList<string> Wrap(Graphics graphics, string text, Font font, float width)
    {
        var lines = new List<string>();
        using var format = new StringFormat(StringFormat.GenericTypographic) { FormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.MeasureTrailingSpaces };
        foreach (string paragraph in text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
        {
            string remaining = paragraph.Trim();
            if (remaining.Length == 0) { lines.Add(""); continue; }
            while (remaining.Length > 0)
            {
                int[] elements = StringInfo.ParseCombiningCharacters(remaining);
                int low = 1, high = elements.Length, fit = 0;
                while (low <= high)
                {
                    int middle = (low + high) / 2;
                    int length = middle == elements.Length ? remaining.Length : elements[middle];
                    if (graphics.MeasureString(remaining[..length], font, int.MaxValue, format).Width <= width)
                    { fit = length; low = middle + 1; }
                    else high = middle - 1;
                }
                if (fit == 0) throw new BusinessRuleException("The receipt text cannot fit the selected paper width.");
                int cut = fit;
                if (fit < remaining.Length)
                    for (int i = fit - 1; i > 0; i--) if (char.IsWhiteSpace(remaining[i])) { cut = i; break; }
                lines.Add(remaining[..cut].TrimEnd());
                remaining = remaining[cut..].TrimStart();
            }
        }
        return lines;
    }
}
