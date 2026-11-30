using System.ComponentModel;
using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Forms.Books;

public partial class BookManagement : Form, IBookManagementView
{
    private readonly FormDataRefresh _updates;
    private readonly int _actorID;
    private BookManagementPresenter? _presenter;
    private IReadOnlyList<BookManagementRowViewModel> _records = Array.Empty<BookManagementRowViewModel>();
    private string _searchTerm = string.Empty;
    private string _selectedBookID = string.Empty;

    public BookManagement() : this(0) { }
    public BookManagement(int actorID)
    {
        InitializeComponent();
        _actorID = actorID;
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
        {
            _updates = null!;
            return;
        }
        designRowTemplate.Visible = false;
        _updates = new FormDataRefresh(this, LibraryData.Books | LibraryData.Loans, LoadBooks);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!TopLevel || LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode) return;
        // Keep the existing DPI-scaled window inside the current monitor's working area.
        Rectangle area = Screen.FromControl(this).WorkingArea;
        MinimumSize = new Size(Math.Min(MinimumSize.Width, area.Width), Math.Min(MinimumSize.Height, area.Height));
        if (Width > area.Width || Height > area.Height)
        {
            int width = Math.Min(Width, area.Width), height = Math.Min(Height, area.Height);
            Bounds = new Rectangle(area.Left + (area.Width - width) / 2, area.Top + (area.Height - height) / 2, width, height);
        }
    }

    internal void AttachPresenter(BookManagementPresenter presenter) => _presenter = presenter;
    string IBookManagementView.SearchTerm => _searchTerm;
    void IBookManagementView.BindSummary(BookManagementSummaryViewModel summary)
    {
        pillActive.BindValue(summary.ActiveTitles);
        pillCopies.BindValue(summary.TotalCopies);
        pillLoans.BindValue(summary.CopiesOnLoan);
        pillArchived.BindValue(summary.ArchivedBooks);
    }
    void IBookManagementView.BindBooks(IReadOnlyList<BookManagementRowViewModel> rows)
    {
        _records = rows;
        if (_selectedBookID.Length > 0 && !rows.Any(book => book.BookID == _selectedBookID)) ResetEditor();
        int scroll = -recordsList.AutoScrollPosition.Y;
        recordsList.SuspendLayout();
        try
        {
            foreach (var row in recordsList.Controls.OfType<CatalogBookRow>().Where(row => row != designRowTemplate).ToArray())
            {
                recordsList.Controls.Remove(row);
                row.Dispose();
            }
            foreach (var book in rows)
            {
                var row = new CatalogBookRow { Dock = DockStyle.Top };
                row.BindBook(book);
                row.SetSelected(book.BookID == _selectedBookID);
                row.SelectionRequested += CatalogRow_SelectionRequested;
                recordsList.Controls.Add(row);
                row.BringToFront();
            }
        }
        finally { recordsList.ResumeLayout(true); }
        recordsList.AutoScrollPosition = new Point(0, scroll);
        lblCatalogEmpty.Visible = rows.Count == 0;
        if (lblCatalogEmpty.Visible) lblCatalogEmpty.BringToFront();
        SetActionState();
    }

    private void CatalogRow_SelectionRequested(object? sender, EventArgs e)
    {
        if (sender is not CatalogBookRow row) return;
        var book = _records.FirstOrDefault(record => record.BookID == row.BookID);
        if (book is null) return;
        _selectedBookID = book.BookID;
        txtBookID.Text = book.BookID;
        txtTitle.Text = book.Title;
        txtAuthor.Text = book.Author;
        txtCategory.Text = book.Category;
        txtQuantity.Text = book.Quantity.ToString();
        txtSummary.Text = book.Summary;
        lblEditHeading.Text = "Edit book";
        lblEditHint.Text = "Change the fields, then choose Update.";
        SetActionState();
    }

    private void SetActionState()
    {
        var selected = _records.FirstOrDefault(book => book.BookID == _selectedBookID);
        bool canEdit = selected is not null && !selected.Status.Equals("Archived", StringComparison.OrdinalIgnoreCase)
            && !selected.Status.Equals("Removed", StringComparison.OrdinalIgnoreCase);
        btnUpdate.Enabled = btnDelete.Enabled = canEdit;
        btnAdd.Enabled = _selectedBookID.Length == 0;
        foreach (var row in recordsList.Controls.OfType<CatalogBookRow>())
            row.SetSelected(_selectedBookID.Length > 0 && row.BookID == _selectedBookID);
    }

    private async Task LoadBooks()
    {
        if (_presenter is null) return;
        await _presenter.LoadAsync(_updates.Token);
        if (_selectedBookID.Length == 0 && txtBookID.Text.Length == 0)
            txtBookID.Text = await GenerateBookID();
    }
    private async Task<string> GenerateBookID() => _presenter is null
        ? string.Empty : await _presenter.GenerateBookIdAsync(_updates.Token);

    private void ResetEditor()
    {
        _selectedBookID = string.Empty;
        txtBookID.Clear(); txtTitle.Clear(); txtAuthor.Clear();
        txtCategory.Clear(); txtQuantity.Clear(); txtSummary.Clear();
        lblEditHeading.Text = "New book";
        lblEditHint.Text = "Fill in the details, then choose Add book.";
        SetActionState();
    }
    private async Task ClearFields()
    {
        ResetEditor();
        txtBookID.Text = await GenerateBookID();
        txtTitle.Focus();
    }
    private bool TryReadBook(string id, out Book book)
    {
        book = new Book();
        if (!int.TryParse(txtQuantity.Text.Trim(), out int quantity) || quantity <= 0)
        {
            MessageBox.Show(this, "Quantity must be a whole number greater than 0.", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtAuthor.Text) || string.IsNullOrWhiteSpace(txtCategory.Text))
        {
            MessageBox.Show(this, "Please complete the title, author, and category.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        book = new Book { BookID = id, Title = txtTitle.Text.Trim(), Author = txtAuthor.Text.Trim(),
            Category = txtCategory.Text.Trim(), Summary = txtSummary.Text.Trim(), Quantity = quantity, AvailableQuantity = quantity };
        return true;
    }

    private async void btnAdd_Click(object? sender, EventArgs e)
    {
        await _updates.RunAsync(async () =>
        {
            if (_presenter is null || _selectedBookID.Length > 0 || !TryReadBook(string.Empty, out var fields)) return;
            string id;
            try
            {
                id = await GenerateBookID();
                await _presenter.AddAsync(new Book { BookID = id, Title = fields.Title, Author = fields.Author,
                    Category = fields.Category, Summary = fields.Summary, Quantity = fields.Quantity, AvailableQuantity = fields.Quantity }, _updates.Token);
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex) { MessageBox.Show(this, "Unable to add book.\n\n" + ApplicationDiagnostics.FailureMessage(ex, "BookManagement operation"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            ResetEditor();
            MessageBox.Show(this, "Book added successfully!\n\nBook ID: " + id, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }, writes: true);
    }
    private async void btnUpdate_Click(object? sender, EventArgs e)
    {
        await _updates.RunAsync(async () =>
        {
            var selected = _records.FirstOrDefault(record => record.BookID == _selectedBookID);
            if (_presenter is null || selected is null || selected.Status.Equals("Archived", StringComparison.OrdinalIgnoreCase)
                || selected.Status.Equals("Removed", StringComparison.OrdinalIgnoreCase) || !TryReadBook(_selectedBookID, out var book)) return;
            try
            {
                var result = await _presenter.UpdateAsync(book, _updates.Token);
                if (result.Outcome == BookUpdateOutcome.NotFound) { MessageBox.Show(this, "Book not found. It may have been removed from the catalog."); return; }
                if (result.Outcome == BookUpdateOutcome.QuantityBelowBorrowedCopies)
                {
                    MessageBox.Show(this, "Quantity cannot be less than the number of currently borrowed copies.\n\nBorrowed copies: " + result.BorrowedCopies,
                        "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex) { MessageBox.Show(this, "Unable to update book.\n\n" + ApplicationDiagnostics.FailureMessage(ex, "BookManagement operation"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            ResetEditor();
            MessageBox.Show(this, "Book updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }, writes: true);
    }
    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        await _updates.RunAsync(async () =>
        {
            string id = _selectedBookID;
            if (_presenter is null || id.Length == 0 || !_records.Any(book => book.BookID == id)) return;
            if (MessageBox.Show(this, "Archive this record? It will be hidden from active lists. Its history is preserved and it can be restored.",
                "Archive", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { await _presenter.SetActiveAsync(_actorID, id, false, _updates.Token); }
            catch (ArchiveOperationException ex) { MessageBox.Show(this, ApplicationDiagnostics.FailureMessage(ex, "BookManagement operation"), "Unable to archive", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            catch (OperationCanceledException) { throw; }
            catch (Exception) { MessageBox.Show(this, "Unable to archive. The record was not changed. Try again or contact your administrator.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            ResetEditor();
            MessageBox.Show(this, "Record archived successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }, writes: true);
    }
    private async void btnClear_Click(object? sender, EventArgs e) => await _updates.RunAsync(ClearFields);

    private async void btnSearch_Click(object? sender, EventArgs e)
    {
        _searchTerm = txtSearch.Text.Trim();
        await _updates.RefreshAsync();
    }
    private void txtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        btnSearch.PerformClick();
    }


}
