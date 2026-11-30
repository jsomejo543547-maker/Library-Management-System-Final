using System.ComponentModel;
using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Forms.Books;

public partial class UnavailableBooksForm : Form, IUnavailableBooksView
{
    private readonly FormDataRefresh _updates;
    private readonly int _actorID;
    private UnavailableBooksPresenter? _presenter;
    private IReadOnlyList<BookManagementRowViewModel> _books = Array.Empty<BookManagementRowViewModel>();
    private string selectedBookID = string.Empty;

    public UnavailableBooksForm() : this(0) { }
    public UnavailableBooksForm(int actorID)
    {
        InitializeComponent();
        _actorID = actorID;
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
        {
            _updates = null!;
            return;
        }
        designRowTemplate.Visible = false;
        lblRemovedCount.Text = "Loading removed books…";
        _updates = new FormDataRefresh(this, LibraryData.Books, LoadUnavailableBooks);
    }

    internal void AttachPresenter(UnavailableBooksPresenter presenter) => _presenter = presenter;

    void IUnavailableBooksView.BindBooks(IReadOnlyList<BookManagementRowViewModel> rows)
    {
        _books = rows;
        ApplyFilter();
    }

    private void txtSearch_TextChanged(object? sender, EventArgs e) => ApplyFilter();

    private void ApplyFilter()
    {
        string search = txtSearch.Text.Trim();
        var visible = _books.Where(book => search.Length == 0 ||
            book.Title.Contains(search, StringComparison.CurrentCultureIgnoreCase) ||
            book.Author.Contains(search, StringComparison.CurrentCultureIgnoreCase) ||
            book.BookID.Contains(search, StringComparison.CurrentCultureIgnoreCase) ||
            book.Category.Contains(search, StringComparison.CurrentCultureIgnoreCase)).ToList();
        if (!visible.Any(book => book.BookID == selectedBookID)) selectedBookID = string.Empty;
        int scroll = -recordsList.AutoScrollPosition.Y;
        recordsList.SuspendLayout();
        try
        {
            // Only database records instantiate the designer-defined reusable row template.
            foreach (var row in recordsList.Controls.OfType<ArchivedBookRow>()
                .Where(row => row != designRowTemplate).ToArray())
            {
                recordsList.Controls.Remove(row);
                row.Dispose();
            }
            for (int i = 0; i < visible.Count; i++)
            {
                var row = new ArchivedBookRow { Dock = DockStyle.Top };
                row.BindBook(visible[i]);
                row.SetSelected(visible[i].BookID == selectedBookID);
                row.SelectionRequested += Record_SelectionRequested;
                recordsList.Controls.Add(row);
                row.BringToFront();
            }
        }
        finally { recordsList.ResumeLayout(true); }
        recordsList.AutoScrollPosition = new Point(0, scroll);
        lblRemovedCount.Text = search.Length == 0
            ? $"{_books.Count} removed {(_books.Count == 1 ? "book" : "books")}" 
            : $"{visible.Count} of {_books.Count} removed books";
        emptyState.Visible = visible.Count == 0;
        recordsList.Visible = visible.Count > 0;
        if (emptyState.Visible) emptyState.BringToFront();
        lblEmptyTitle.Text = _books.Count == 0 ? "Nothing removed" : "No matches";
        lblEmptyMessage.Text = _books.Count == 0
            ? "Books you remove from the catalog will appear here."
            : "Try a different title or author.";
        UpdateRestoreSelection();
    }

    private void Record_SelectionRequested(object? sender, EventArgs e)
    {
        if (sender is not ArchivedBookRow row) return;
        selectedBookID = selectedBookID == row.BookID ? string.Empty : row.BookID;
        foreach (var record in recordsList.Controls.OfType<ArchivedBookRow>())
            record.SetSelected(record.BookID == selectedBookID && selectedBookID.Length > 0);
        UpdateRestoreSelection();
    }

    private void UpdateRestoreSelection()
    {
        btnRestore.Enabled = !string.IsNullOrEmpty(selectedBookID);
        lblSelectionHint.Text = btnRestore.Enabled ? "1 book selected" : "Select one book to restore.";
    }

    private async Task LoadUnavailableBooks()
    {
        if (_presenter is not null) await _presenter.LoadAsync(_updates.Token);
    }

    private async void btnRestore_Click(object? sender, EventArgs e)
    {
        await _updates.RunAsync(async () =>
        {
            string id = selectedBookID;
            if (!_books.Any(book => book.BookID == id)) return;
            if (MessageBox.Show(this, "Restore this record to active use?", "Restore",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                if (_presenter is null) return;
                await _presenter.RestoreAsync(_actorID, id, _updates.Token);
                selectedBookID = string.Empty;
                // The commit succeeded: remove the stale selection even if the follow-up read fails.
                _books = _books.Where(book => book.BookID != id).ToList();
                ApplyFilter();
                MessageBox.Show(this, "Record restored successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArchiveOperationException ex)
            {
                MessageBox.Show(this, ApplicationDiagnostics.FailureMessage(ex, "Restore book"), "Unable to restore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception)
            {
                MessageBox.Show(this, "Unable to restore. The record was not changed. Try again or contact your administrator.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }, writes: true);
        // Presenter publication also refreshes the other open catalog views through FormDataRefresh.
    }

}

