using System.ComponentModel;

using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Library_Management_System_v0._1.Controls
{
    /// <summary>DataGridView with the HTML mockup's avatar, hover, and selected-row treatment.</summary>
    [DesignerCategory("Code")]
    [ToolboxItem(true)]
    public partial class StudentGridView : DataGridView
    {
        private int _hoveredRow = -1;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new DataGridViewColumnCollection Columns => base.Columns;

        public StudentGridView()
        {
            InitializeComponent();
            DoubleBuffered = true;
            BackgroundColor = Color.White;
            BorderStyle = BorderStyle.None;
            CellBorderStyle = DataGridViewCellBorderStyle.None;
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            RowHeadersVisible = false;
            EnableHeadersVisualStyles = false;
            ColumnHeadersHeight = 40;
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            RowTemplate.Height = 54;
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            MultiSelect = false;
            ReadOnly = true;
            AllowUserToAddRows = false;
            AllowUserToDeleteRows = false;
            ScrollBars = ScrollBars.Both;
            GridColor = ThemeTokens.Separator;
            DefaultCellStyle.BackColor = Color.White;
            DefaultCellStyle.ForeColor = ThemeTokens.Ink;
            DefaultCellStyle.SelectionBackColor = ThemeTokens.SelectedRow;
            DefaultCellStyle.SelectionForeColor = ThemeTokens.Ink;
            DefaultCellStyle.Font = ThemeTokens.BodyFont(9.5f);
            ColumnHeadersDefaultCellStyle.BackColor = ThemeTokens.Cream;
            ColumnHeadersDefaultCellStyle.ForeColor = ThemeTokens.Maroon;
            ColumnHeadersDefaultCellStyle.Font = ThemeTokens.BodyFont(9.5f, FontStyle.Bold);
            ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 0, 5, 0);
            CellPainting += StudentGridView_CellPainting;
            MouseMove += StudentGridView_MouseMove;
            MouseLeave += StudentGridView_MouseLeave;
        }

        private void StudentGridView_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex == -1)
            {
                if (e.ColumnIndex < 0) return;
                e.Graphics!.SmoothingMode = SmoothingMode.AntiAlias;
                using var brush = new SolidBrush(ThemeTokens.Cream);
                e.Graphics.FillRectangle(brush, e.CellBounds);
                string header = Columns[e.ColumnIndex]!.HeaderText;
                // Same left inset as the cell text below, so headers line up with their columns.
                int pad = Columns[e.ColumnIndex]!.Name == "FullName" ? 14 : 12;
                var headerRect = new Rectangle(e.CellBounds.Left + pad, e.CellBounds.Top, Math.Max(0, e.CellBounds.Width - pad), e.CellBounds.Height);
                TextRenderer.DrawText(e.Graphics, header, ColumnHeadersDefaultCellStyle.Font, headerRect,
                    ThemeTokens.Maroon, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                e.Handled = true;
                return;
            }

            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string column = Columns[e.ColumnIndex]!.Name;

            bool selected = Rows[e.RowIndex].Selected;
            bool hovered = e.RowIndex == _hoveredRow;
            Color rowColor = selected ? ThemeTokens.SelectedRow : hovered ? ThemeTokens.HoverRow : Color.White;
            Graphics g = e.Graphics!;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            using (var background = new SolidBrush(rowColor)) g.FillRectangle(background, e.CellBounds);
            using (var separator = new Pen(ThemeTokens.Separator, 1f))
                g.DrawLine(separator, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);

            if (column == "FullName")
            {
                if (selected)
                    using (var marker = new SolidBrush(ThemeTokens.Maroon)) g.FillRectangle(marker, e.CellBounds.Left, e.CellBounds.Top, 4, e.CellBounds.Height);
                int diameter = 32;
                var avatar = new Rectangle(e.CellBounds.Left + 14, e.CellBounds.Top + (e.CellBounds.Height - diameter) / 2, diameter, diameter);
                using (var avatarBrush = new SolidBrush(ThemeTokens.Maroon)) g.FillEllipse(avatarBrush, avatar);
                string initials = GetInitials(Convert.ToString(e.Value));
                TextRenderer.DrawText(g, initials, ThemeTokens.BodyFont(8.5f, FontStyle.Bold), avatar, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                var nameRect = new Rectangle(avatar.Right + 10, e.CellBounds.Top, Math.Max(0, e.CellBounds.Right - avatar.Right - 16), e.CellBounds.Height);
                TextRenderer.DrawText(g, Convert.ToString(e.Value) ?? string.Empty, DefaultCellStyle.Font ?? Font, nameRect, ThemeTokens.Ink,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
            else
            {
                var textRect = Rectangle.Inflate(e.CellBounds, -12, 0);
                Color textColor = column == "Borrowed" ? ThemeTokens.MaroonDeep : ThemeTokens.Ink;
                TextRenderer.DrawText(g, Convert.ToString(e.Value) ?? string.Empty, DefaultCellStyle.Font ?? Font, textRect, textColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
            e.Handled = true;
        }

        private void StudentGridView_MouseMove(object? sender, MouseEventArgs e)
        {
            int row = HitTest(e.X, e.Y).RowIndex;
            if (_hoveredRow == row) return;
            int old = _hoveredRow;
            _hoveredRow = row;
            if (old >= 0 && old < Rows.Count) InvalidateRow(old);
            if (row >= 0 && row < Rows.Count) InvalidateRow(row);
        }

        private void StudentGridView_MouseLeave(object? sender, EventArgs e)
        {
            if (_hoveredRow >= 0 && _hoveredRow < Rows.Count) InvalidateRow(_hoveredRow);
            _hoveredRow = -1;
        }

        private static string GetInitials(string? fullName)
        {
            string[] parts = (fullName ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return "?";
            if (parts.Length == 1) return parts[0].Length > 1 ? parts[0][..2].ToUpperInvariant() : parts[0].ToUpperInvariant();
            return string.Concat(char.ToUpperInvariant(parts[0][0]), char.ToUpperInvariant(parts[^1][0]));
        }
    }
}
