using System.ComponentModel;
using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Forms.Loans;

public partial class BorrowingForm : Form, IBorrowingView
{
    private readonly FormDataRefresh _updates;
    private BorrowingPresenter? _presenter;
    private bool _studentsLoaded, _binding, _submitting;
    private string _operationWarning = string.Empty;

    public BorrowingForm()
    {
        InitializeComponent();
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
        {
            _updates = null!;
            return;
        }
        dtpDueDate.MinDate = DateTime.Today;
        dtpDueDate.Value = DateTime.Today.AddDays(7);
        UpdateSummary();
        _updates = new FormDataRefresh(this, LibraryData.Students | LibraryData.Books | LibraryData.Loans, async () =>
        {
            if (_presenter is null) return;
            if (!_studentsLoaded) { await LoadStudents(); _studentsLoaded = true; }
            await LoadBooks();
        }, data =>
        {
            // A loan or return changes the outstanding count even if account data does not change.
            if ((data & (LibraryData.Students | LibraryData.Loans)) != 0) _studentsLoaded = false;
        });
    }

    internal void AttachPresenter(BorrowingPresenter presenter) => _presenter = presenter;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (!TopLevel || LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode) return;
        Rectangle area = Screen.FromControl(this).WorkingArea;
        MinimumSize = new Size(Math.Min(MinimumSize.Width, area.Width), Math.Min(MinimumSize.Height, area.Height));
        if (Width > area.Width || Height > area.Height)
            Bounds = new Rectangle(area.Left, area.Top, Math.Min(Width, area.Width), Math.Min(Height, area.Height));
    }

    void IBorrowingView.BindStudents(IReadOnlyList<StudentChoiceViewModel> students)
    {
        int? prior = (cmbStudent.SelectedItem as StudentChoiceViewModel)?.UserID;
        _binding = true;
        try
        {
            cmbStudent.DisplayMember = nameof(StudentChoiceViewModel.FullName);
            cmbStudent.ValueMember = nameof(StudentChoiceViewModel.UserID);
            cmbStudent.DataSource = students.ToList();
            cmbStudent.SelectedIndex = prior.HasValue ? students.ToList().FindIndex(s => s.UserID == prior.Value) : -1;
            if (prior.HasValue && cmbStudent.SelectedIndex < 0)
                _operationWarning = "This student is archived or unavailable. Select an active student.";
        }
        finally { _binding = false; }
        UpdateSummary();
    }

    void IBorrowingView.BindBooks(IReadOnlyList<BookChoiceViewModel> books)
    {
        string? prior = (cmbBook.SelectedItem as BookChoiceViewModel)?.BookID;
        _binding = true;
        try
        {
            cmbBook.DisplayMember = nameof(BookChoiceViewModel.Title);
            cmbBook.ValueMember = nameof(BookChoiceViewModel.BookID);
            cmbBook.DataSource = books.ToList();
            cmbBook.SelectedIndex = prior is null ? -1 : books.ToList().FindIndex(b => b.BookID == prior);
            if (prior is not null && cmbBook.SelectedIndex < 0)
                _operationWarning = "This book is archived or has no available copies. Select an available book.";
        }
        finally { _binding = false; }
        UpdateSummary();
    }

    private async Task LoadStudents()
    {
        if (_presenter is not null) await _presenter.LoadStudentsAsync(_updates.Token);
    }

    private async Task LoadBooks()
    {
        if (_presenter is not null) await _presenter.LoadBooksAsync(_updates.Token);
    }

    private void SelectionChanged(object? sender, EventArgs e)
    {
        if (_binding) return;
        _operationWarning = string.Empty;
        UpdateSummary();
    }

    private void Lookup_Format(object? sender, ListControlConvertEventArgs e)
    {
        if (sender is not ComboBox combo) return;
        string text = e.ListItem switch
        {
            StudentChoiceViewModel student => student.FullName,
            BookChoiceViewModel book => book.Title,
            _ => e.Value?.ToString() ?? string.Empty
        };
        // Guna wraps overly long selected items. Keep a single readable line; the summary
        // retains the complete name/title, while selection continues to use the real ID.
        text = text.Replace('\r', ' ').Replace('\n', ' ');
        int width = Math.Max(40, combo.ClientSize.Width - 100);
        const TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;
        if (TextRenderer.MeasureText(text, combo.Font, Size.Empty, flags).Width <= width) { e.Value = text; return; }
        int low = 0, high = text.Length;
        while (low < high)
        {
            int middle = (low + high + 1) / 2;
            if (TextRenderer.MeasureText(text[..middle] + "…", combo.Font, Size.Empty, flags).Width <= width) low = middle;
            else high = middle - 1;
        }
        e.Value = text[..low] + "…";
    }

    private string ValidationMessage()
    {
        if (cmbStudent.SelectedItem is not StudentChoiceViewModel student || student.UserID <= 0)
            return cmbStudent.Items.Count == 0 ? "No active students are available." : "Please select a student.";
        if (cmbBook.SelectedItem is not BookChoiceViewModel book || string.IsNullOrWhiteSpace(book.BookID))
            return cmbBook.Items.Count == 0 ? "No active books with available copies remain." : "Please select a book.";
        if (book.AvailableQuantity <= 0) return "This book is no longer available.";
        if (dtpDueDate.Value.Date < DateTime.Today) return "The due date cannot be before today.";
        return string.Empty;
    }

    private void UpdateSummary()
    {
        StudentChoiceViewModel? student = cmbStudent.SelectedItem as StudentChoiceViewModel;
        BookChoiceViewModel? book = cmbBook.SelectedItem as BookChoiceViewModel;
        bool empty = student is null && book is null;
        summaryLayout.SuspendLayout();
        lblSummaryEmpty.Visible = empty;
        bookPreview.Visible = book is not null;
        summaryFacts.Visible = !empty;
        lblPreviewTitle.Text = book is null ? "Selected book" : string.IsNullOrWhiteSpace(book.Title) ? "Untitled book" : book.Title;
        lblPreviewAuthor.Text = book is null ? "Author" : string.IsNullOrWhiteSpace(book.Author) ? "Author unavailable" : book.Author;
        lblPreviewCategory.Text = book is null ? "Category" : string.IsNullOrWhiteSpace(book.Category) ? "Uncategorized" : book.Category;
        lblSummaryStudent.Text = student?.FullName ?? "Not chosen";
        lblCurrentLoans.Text = student?.CurrentLoans.ToString("N0") ?? "—";
        lblCopiesLeft.Text = book is null ? "—" : $"{book.AvailableQuantity:N0} of {book.Quantity:N0}";
        lblSummaryDue.Text = dtpDueDate.Value.ToString("MMM d, yyyy");
        int days = (dtpDueDate.Value.Date - DateTime.Today).Days;
        lblLoanLength.Text = days < 0 ? "Invalid date" : $"{days} {(days == 1 ? "day" : "days")}";
        string warning = _operationWarning.Length > 0 ? _operationWarning : ValidationMessage();
        warningPanel.Visible = warning.Length > 0 && (!empty || _operationWarning.Length > 0 || cmbStudent.Items.Count == 0 || cmbBook.Items.Count == 0);
        lblWarning.Text = warning;
        btnBorrow.Enabled = !_submitting && warning.Length == 0;
        foreach (var button in new[] { btnOneWeek, btnTwoWeeks, btnThreeWeeks })
        {
            int duration = Convert.ToInt32(button.Tag);
            bool selected = days == duration;
            DateTime target = DateTime.Today.AddDays(duration);
            button.Enabled = !_submitting && target >= dtpDueDate.MinDate.Date && target <= dtpDueDate.MaxDate.Date;
            button.FillColor = selected ? Color.FromArgb(128, 0, 32) : Color.White;
            button.ForeColor = selected ? Color.White : Color.FromArgb(128, 0, 32);
            button.BorderColor = selected ? Color.FromArgb(128, 0, 32) : Color.FromArgb(227, 203, 184);
            button.HoverState.FillColor = selected ? Color.FromArgb(160, 20, 56) : Color.FromArgb(249, 227, 232);
            button.HoverState.ForeColor = selected ? Color.White : Color.FromArgb(128, 0, 32);
        }
        summaryLayout.ResumeLayout(true);
    }

    private void QuickDate_Click(object? sender, EventArgs e)
    {
        if (sender is not Guna.UI2.WinForms.Guna2Button button) return;
        DateTime date = DateTime.Today.AddDays(Convert.ToInt32(button.Tag));
        if (date < dtpDueDate.MinDate.Date || date > dtpDueDate.MaxDate.Date) return;
        dtpDueDate.Value = date;
        SelectionChanged(sender, e);
    }

    private async void btnBorrow_Click(object? sender, EventArgs e) => await SubmitBorrowAsync();

    private async Task SubmitBorrowAsync()
    {
        if (_submitting || _presenter is null || _updates is null || _updates.IsBusy) return;
        string validation = ValidationMessage();
        if (validation.Length > 0) { _operationWarning = validation; UpdateSummary(); return; }
        int studentId = ((StudentChoiceViewModel)cmbStudent.SelectedItem!).UserID;
        string bookId = ((BookChoiceViewModel)cmbBook.SelectedItem!).BookID;
        DateTime dueDate = dtpDueDate.Value.Date;
        _submitting = true;
        UpdateSummary();
        try
        {
            await _updates.RunAsync(async () =>
            {
                try
                {
                    BorrowingOutcome outcome = await _presenter.BorrowAsync(studentId, bookId, dueDate, _updates.Token);
                    switch (outcome)
                    {
                        case BorrowingOutcome.Success:
                            _operationWarning = string.Empty;
                            MessageBox.Show(this, "Book borrowed successfully!", "Borrow Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            break;
                        case BorrowingOutcome.AlreadyBorrowed:
                            _operationWarning = "This student already has this book borrowed.";
                            MessageBox.Show(this, _operationWarning, "Already Borrowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        case BorrowingOutcome.BookUnavailable:
                            _operationWarning = "This book is no longer available.";
                            MessageBox.Show(this, _operationWarning, "Not Available", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            break;
                        case BorrowingOutcome.StudentUnavailable:
                            throw new InvalidOperationException("This student is archived or unavailable. Select an active student.");
                        default:
                            throw new InvalidOperationException("Book not found. It may have been archived.");
                    }
                    // Success already publishes a committed change and queues one
                    // reload through FormDataRefresh. An availability rejection has
                    // no change event, so explicitly queue its lookup refresh.
                    if (outcome == BorrowingOutcome.BookUnavailable)
                    {
                        _studentsLoaded = false;
                        await _updates.RefreshAsync();
                    }
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception exception)
                {
                    _operationWarning = ApplicationDiagnostics.FailureMessage(exception, "BorrowingForm operation");
                    MessageBox.Show(this, "Unable to borrow the book.\n\n" + ApplicationDiagnostics.FailureMessage(exception, "BorrowingForm operation"), "Borrow Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }, writes: true);
        }
        finally
        {
            _submitting = false;
            if (!IsDisposed) UpdateSummary();
        }
    }

    private void btnClear_Click(object? sender, EventArgs e) => ClearFields();

    private void ClearFields()
    {
        if (_submitting) return;
        _binding = true;
        try
        {
            cmbStudent.SelectedIndex = -1;
            cmbBook.SelectedIndex = -1;
            dtpDueDate.MinDate = DateTime.Today;
            dtpDueDate.Value = DateTime.Today.AddDays(7);
            _operationWarning = string.Empty;
        }
        finally { _binding = false; }
        UpdateSummary();
    }

}
