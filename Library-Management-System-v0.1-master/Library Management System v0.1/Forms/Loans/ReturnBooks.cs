using System.ComponentModel;
using System.Data;

using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Forms.Loans
{
    internal enum ReturnLoanFilter { All, Overdue, DueNextSevenDays }

    public partial class ReturnBooks : Form, IReturnBooksView
    {
        private readonly FormDataRefresh _updates;
        private ReturnBooksPresenter? _presenter;
        private IReadOnlyList<ActiveLoanRowViewModel> _records = Array.Empty<ActiveLoanRowViewModel>();


        private int selectedBorrowID = 0;
        private static readonly Font GridTitleFont = ThemeTokens.BodyFont(9.5F, FontStyle.Bold);
        private static readonly Font GridDetailFont = ThemeTokens.BodyFont(9F);
        public ReturnBooks()
        {
            InitializeComponent();
            dgvBorrowRecords.CellPainting += dgvBorrowRecords_CellPainting;
            dgvBorrowRecords.MouseMove += dgvBorrowRecords_MouseMove;
            dgvBorrowRecords.MouseLeave += dgvBorrowRecords_MouseLeave;
            dgvBorrowRecords.DataBindingComplete += dgvBorrowRecords_DataBindingComplete;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
            {
                _updates = null!;
                return;
            }
            _updates = new FormDataRefresh(this, LibraryData.Loans | LibraryData.Books | LibraryData.Students, async () => { await LoadBorrowRecords(); });
        }

        private int hoveredRowIndex = -1;

        internal void AttachPresenter(ReturnBooksPresenter presenter) => _presenter = presenter;

        void IReturnBooksView.BindBorrowRecords(IReadOnlyList<ActiveLoanRowViewModel> rows)
        {
            _records = rows;
            ApplyLoanFilter();
        }

        internal void SetLoanFilter(ReturnLoanFilter filter)
        {
            if (cmbLoanFilter.SelectedIndex == (int)filter) return;
            cmbLoanFilter.SelectedIndex = (int)filter;
        }

        private void cmbLoanFilter_SelectedIndexChanged(object? sender, EventArgs e) => ApplyLoanFilter();

        private void ApplyLoanFilter()
        {
            DateTime today = DateTime.Today;
            var filter = (ReturnLoanFilter)Math.Max(0, cmbLoanFilter.SelectedIndex);
            dgvBorrowRecords.DataSource = _records.Where(row => filter switch
            {
                ReturnLoanFilter.Overdue => row.DueDate.Date < today,
                ReturnLoanFilter.DueNextSevenDays => row.DueDate.Date >= today && row.DueDate.Date <= today.AddDays(7),
                _ => true
            }).ToList();
            FormatDates();
            dgvBorrowRecords.ClearSelection();
            dgvBorrowRecords.CurrentCell = null;
            selectedBorrowID = 0;
            SetSelectedLoanDetails(null);
            UpdateEmptyState();
        }

        private async Task LoadBorrowRecords()
        {
            if (_presenter is null) return;
            await _presenter.LoadAsync(_updates.Token);
        }
        private void FormatDates()
        {
            foreach (string name in new[] { "BorrowDate", "DueDate", "ReturnDate" })
                if (dgvBorrowRecords.Columns[name] is { } column)
                    column.DefaultCellStyle.Format = "MMM dd, yyyy";
        }

        private void dgvBorrowRecords_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvBorrowRecords.Rows[e.RowIndex];

            selectedBorrowID =
                Convert.ToInt32(
                    row.Cells["BorrowID"].Value);

            if (row.Cells["DueDate"].Value != null &&
                row.Cells["DueDate"].Value != DBNull.Value)
            {
                DateTime date = Convert.ToDateTime(row.Cells["DueDate"].Value).Date;
                DateTime min = dtpDueDate.MinDate.Date;
                DateTime max = dtpDueDate.MaxDate.Date;
                dtpDueDate.Value = date < min ? min : date > max ? max : date;
            }
            SetSelectedLoanDetails(row);
        }

        private void dgvBorrowRecords_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvBorrowRecords.SelectedRows.Count == 0)
            {
                selectedBorrowID = 0;
                SetSelectedLoanDetails(null);
                return;
            }

            DataGridViewRow row = dgvBorrowRecords.SelectedRows[0];
            if (row.IsNewRow || row.Cells["BorrowID"].Value == null) return;
            selectedBorrowID = Convert.ToInt32(row.Cells["BorrowID"].Value);
            if (row.Cells["DueDate"].Value != null && row.Cells["DueDate"].Value != DBNull.Value)
            {
                DateTime date = Convert.ToDateTime(row.Cells["DueDate"].Value).Date;
                DateTime min = dtpDueDate.MinDate.Date;
                DateTime max = dtpDueDate.MaxDate.Date;
                dtpDueDate.Value = date < min ? min : date > max ? max : date;
            }
            SetSelectedLoanDetails(row);
        }

        private void dgvBorrowRecords_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            UpdateEmptyState();
        }

        private void UpdateEmptyState()
        {
            if (lblRecordsCount == null || lblEmptyState == null || dgvBorrowRecords == null) return;
            int count = dgvBorrowRecords.Rows.Count;
            var filter = (ReturnLoanFilter)Math.Max(0, cmbLoanFilter.SelectedIndex);
            lblRecordsCount.Text = count == 1 ? "1 loan" : $"{count:N0} loans";
            lblRecordsHeading.Text = filter == ReturnLoanFilter.Overdue ? "Overdue loans" : filter == ReturnLoanFilter.DueNextSevenDays ? "Due in the next 7 days" : "Active borrowing records";
            lblEmptyState.Text = filter == ReturnLoanFilter.Overdue ? "No overdue loans." : filter == ReturnLoanFilter.DueNextSevenDays ? "No loans are due in the next 7 days." : "No active borrowing records.";
            lblEmptyState.Visible = count == 0;
            dgvBorrowRecords.Visible = count > 0;
        }

        private void SetSelectedLoanDetails(DataGridViewRow? row)
        {
            bool selected = row != null && !row.IsNewRow;
            panelUnselected.Visible = !selected;
            panelSelected.Visible = selected;
            dtpDueDate.Enabled = selected;
            btnUpdateDueDate.Enabled = selected;
            btnReturn.Enabled = selected;
            if (!selected) return;

            lblSelectedTitle.Text = Convert.ToString(row!.Cells["Title"].Value) ?? string.Empty;
            lblSelectedStudent.Text = Convert.ToString(row.Cells["StudentName"].Value) ?? string.Empty;
            object? borrowedValue = row.Cells["BorrowDate"].Value;
            lblSelectedBorrowed.Text = borrowedValue == null || borrowedValue == DBNull.Value
                ? "Borrowed date unavailable"
                : "Borrowed " + Convert.ToDateTime(borrowedValue).ToString("MMM d, yyyy");
            dgvBorrowRecords.Invalidate();
        }

        private void dgvBorrowRecords_MouseMove(object? sender, MouseEventArgs e)
        {
            int row = dgvBorrowRecords.HitTest(e.X, e.Y).RowIndex;
            if (row == hoveredRowIndex) return;
            int previous = hoveredRowIndex;
            hoveredRowIndex = row;
            if (previous >= 0 && previous < dgvBorrowRecords.Rows.Count) dgvBorrowRecords.InvalidateRow(previous);
            if (row >= 0 && row < dgvBorrowRecords.Rows.Count) dgvBorrowRecords.InvalidateRow(row);
        }

        private void dgvBorrowRecords_MouseLeave(object? sender, EventArgs e)
        {
            int previous = hoveredRowIndex;
            hoveredRowIndex = -1;
            if (previous >= 0 && previous < dgvBorrowRecords.Rows.Count) dgvBorrowRecords.InvalidateRow(previous);
        }

        private void dgvBorrowRecords_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= dgvBorrowRecords.Rows.Count) return;
            if (e.Graphics is not { } graphics || e.CellStyle is not { } style) return;
            DataGridViewRow row = dgvBorrowRecords.Rows[e.RowIndex];
            bool selected = row.Selected;
            Color back = selected ? ThemeTokens.SelectedRow : e.RowIndex == hoveredRowIndex ? ThemeTokens.HoverRow : Color.White;

            if (dgvBorrowRecords.Columns["Status"] is { } statusColumn && e.ColumnIndex == statusColumn.Index)
            {
                e.PaintBackground(e.CellBounds, true);
                using (var brush = new SolidBrush(back)) graphics.FillRectangle(brush, e.CellBounds);
                DateTime due = DateTime.Today;
                if (row.Cells["DueDate"].Value != null && row.Cells["DueDate"].Value != DBNull.Value)
                    DateTime.TryParse(Convert.ToString(row.Cells["DueDate"].Value), out due);
                int days = (due.Date - DateTime.Today).Days;
                LoanBadgeKind kind = days < 0 ? LoanBadgeKind.Overdue : days <= 2 ? LoanBadgeKind.DueSoon : LoanBadgeKind.OnTime;
                string badge = days < 0 ? $"Overdue {Math.Abs(days)}d" : days == 0 ? "Due today" : days <= 2 ? $"Due in {days}d" : "On time";
                Rectangle bounds = new Rectangle(e.CellBounds.X + 4, e.CellBounds.Y + 14, Math.Max(20, e.CellBounds.Width - 8), 28);
                StatusBadge.Draw(graphics, bounds, badge, kind);
                e.Handled = true;
                return;
            }

            if (dgvBorrowRecords.Columns["Title"] is { } titleColumn && e.ColumnIndex == titleColumn.Index)
            {
                e.PaintBackground(e.CellBounds, true);
                using (var brush = new SolidBrush(back)) graphics.FillRectangle(brush, e.CellBounds);
                if (selected) using (var brush = new SolidBrush(ThemeTokens.Maroon)) graphics.FillRectangle(brush, e.CellBounds.X, e.CellBounds.Y + 8, 4, e.CellBounds.Height - 16);
                Rectangle titleBounds = new Rectangle(e.CellBounds.X + 12, e.CellBounds.Y + 7, e.CellBounds.Width - 18, 23);
                Rectangle dateBounds = new Rectangle(e.CellBounds.X + 12, e.CellBounds.Y + 29, e.CellBounds.Width - 18, 19);
                TextRenderer.DrawText(graphics, Convert.ToString(e.FormattedValue) ?? string.Empty, GridTitleFont, titleBounds, ThemeTokens.Ink,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                object? borrowed = row.Cells["BorrowDate"].Value;
                string secondary = borrowed == null || borrowed == DBNull.Value ? "" : "Borrowed " + Convert.ToDateTime(borrowed).ToString("MMM d");
                TextRenderer.DrawText(graphics, secondary, GridDetailFont, dateBounds, ThemeTokens.Muted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                e.Handled = true;
                return;
            }

            style.BackColor = back;
            style.SelectionBackColor = back;
            if (selected) e.Paint(e.ClipBounds, DataGridViewPaintParts.All);
        }

        private async void btnUpdateDueDate_Click(object sender, EventArgs e)
        {
            await _updates.RunAsync(async () =>
            {
                if (dgvBorrowRecords.CurrentRow == null)
                {
                    MessageBox.Show("Please select a borrow record first.", "No Record Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int borrowID = Convert.ToInt32(dgvBorrowRecords.CurrentRow.Cells["BorrowID"].Value);
                DateTime newDueDate = dtpDueDate.Value.Date;
                if (newDueDate < DateTime.Today)
                {
                    MessageBox.Show("The due date cannot be before today.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (_presenter is null) return;
                try
                {
                    if (!await _presenter.UpdateDueDateAsync(borrowID, newDueDate, _updates.Token))
                    {
                        MessageBox.Show("The record could not be updated.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    MessageBox.Show("Due date updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to update due date.\n\n" + ApplicationDiagnostics.FailureMessage(ex, "ReturnBooks operation"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }, writes: true);
        }
        private async void btnReturn_Click(object sender, EventArgs e)
        {
            await _updates.RunAsync(async () =>
            {
                if (dgvBorrowRecords.CurrentRow == null)
                {
                    MessageBox.Show("Please select a book to return.", "No Book Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DataGridViewRow row = dgvBorrowRecords.CurrentRow;
                int borrowID = Convert.ToInt32(row.Cells["BorrowID"].Value);
                string bookID = row.Cells["BookID"].Value?.ToString() ?? string.Empty;
                string title = row.Cells["Title"].Value?.ToString() ?? string.Empty;
                if (MessageBox.Show("Return this book?\n\nBook: " + title + "\nBook ID: " + bookID,
                    "Confirm Return", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                if (_presenter is null) return;
                try
                {
                    await _presenter.ReturnAsync(borrowID, bookID, _updates.Token);
                    MessageBox.Show("Book returned successfully!", "Return Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to return the book.\n\n" + ApplicationDiagnostics.FailureMessage(ex, "ReturnBooks operation"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }, writes: true);
        }

    }
}
