using System.ComponentModel;

namespace Library_Management_System_v0._1.Forms.Catalog;

public partial class ViewBookForm : Form, IViewBookView
{
    private readonly FormDataRefresh _updates;
    private ViewBookPresenter? _presenter;
    private readonly string bookID;
    private readonly int studentID;
    private bool _viewRecorded;
    private string? _boundSummary;

    // The parameterless constructor lets Visual Studio instantiate the complete static design.
    public ViewBookForm() : this(string.Empty, 0) { }
    public ViewBookForm(string bookID, int studentID)
    {
        this.bookID = bookID;
        this.studentID = studentID;
        InitializeComponent();
        DoubleBuffered = true;
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
        {
            _updates = null!;
            return;
        }
        _updates = new FormDataRefresh(this, LibraryData.Books | LibraryData.Loans, async () =>
        {
            await LoadBookDetails(studentID);
            if (IsDisposed || Disposing || _updates?.Token.IsCancellationRequested == true) return;
            if (!_viewRecorded)
            {
                await RecordBookView(studentID);
                _viewRecorded = true;
            }
        }, disableContent: false);
    }

    protected override CreateParams CreateParams
    {
        get
        {
            var parameters = base.CreateParams;
            if (!DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime &&
                (parameters.ClassStyle & 0x00E0) == 0) parameters.ExStyle |= 0x02000000;
            return parameters;
        }
    }

    internal void BindInitialBook(ViewModels.BookCatalogItemViewModel book)
    {
        // Use the already-loaded SQL record for the first frame. Shown still performs
        // the existing active-only read and records the view exactly once.
        if (!string.Equals(bookID, book.BookID, StringComparison.Ordinal)) return;
        ((IViewBookView)this).ShowBookDetails(book.BookID, book.Title, book.Author, book.Category,
            book.Summary, book.AvailableQuantity, book.Quantity);
    }

    internal void AttachPresenter(ViewBookPresenter presenter) => _presenter = presenter;

    void IViewBookView.ShowBookDetails(string id, string title, string author, string category,
        string summary, int availableCopies, int totalCopies)
    {
        if (IsDisposed || Disposing) return;
        using var redraw = new ControlRedrawScope(designRoot);
        lblBookID.Text = id;
        lblTitle.Text = string.IsNullOrWhiteSpace(title) ? "Untitled book" : title;
        lblAuthor.Text = string.IsNullOrWhiteSpace(author) ? "Author unavailable" : "by " + author;
        lblCategory.Text = lblCategoryValue.Text = string.IsNullOrWhiteSpace(category) ? "Uncategorized" : category;
        lblAvailable.Text = $"{availableCopies} of {totalCopies}";
        bookCover.CoverColor = BookCoverPalette.ForCategory(category);
        bookCover.BindBook(lblTitle.Text, author);
        string text = string.IsNullOrWhiteSpace(summary) ? "No summary is available for this title." : summary;
        if (_boundSummary != text)
        {
            rtbSummary.Text = text;
            _boundSummary = text;
            rtbSummary.SelectionStart = 0;
            rtbSummary.ScrollToCaret();
        }
        SetAvailability(availableCopies <= 0 ? "Unavailable" : availableCopies == 1 ? "Last copy" : "Available");
        BindCopyIndicators(availableCopies, totalCopies);
    }

    void IViewBookView.ShowBookUnavailable()
    {
        if (IsDisposed || Disposing) return;
        using var redraw = new ControlRedrawScope(designRoot);
        // Active-only repository lookup also protects an already-open window after archival.
        lblTitle.Text = "Book unavailable";
        lblAuthor.Text = "This title is no longer in the active catalog.";
        lblBookID.Text = bookID;
        lblCategory.Text = lblCategoryValue.Text = "—";
        lblAvailable.Text = "—";
        bookCover.BindBook("Book unavailable", string.Empty);
        rtbSummary.Text = "Details are unavailable because this book is archived or no longer exists.";
        _boundSummary = rtbSummary.Text;
        SetAvailability("Unavailable");
        BindCopyIndicators(0, 0);
    }

    private void SetAvailability(string status)
    {
        lblAvailability.Text = status;
        availabilityBadge.FillColor = status == "Available" ? Color.FromArgb(227, 242, 232)
            : status == "Last copy" ? Color.FromArgb(255, 240, 214) : Color.FromArgb(251, 227, 225);
        lblAvailability.ForeColor = status == "Available" ? Color.FromArgb(46, 125, 79)
            : status == "Last copy" ? Color.FromArgb(138, 90, 0) : Color.FromArgb(179, 38, 30);
    }

    private void BindCopyIndicators(int available, int total)
    {
        // Six fixed, designer-defined indicators fit at the minimum supported window width.
        // Larger inventories keep the exact numerical value without suggesting a partial total.
        int index = 0;
        foreach (var dot in copyIndicators.Controls.OfType<Guna.UI2.WinForms.Guna2CircleButton>())
        {
            dot.Visible = total > 0 && total <= 6 && index < total;
            dot.FillColor = index < available ? Color.FromArgb(128, 0, 32) : Color.FromArgb(243, 230, 213);
            dot.HoverState.FillColor = dot.FillColor;
            dot.PressedColor = dot.FillColor;
            index++;
        }
        copyIndicators.AccessibleName = $"{available} of {total} copies available";
    }

    private async Task LoadBookDetails(int studentID)
    {
        if (_presenter is not null) await _presenter.LoadAsync(bookID, _updates.Token);
    }

    private async Task RecordBookView(int studentID)
    {
        if (_presenter is not null) await _presenter.RecordViewAsync(studentID, bookID, _updates.Token);
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();

}

