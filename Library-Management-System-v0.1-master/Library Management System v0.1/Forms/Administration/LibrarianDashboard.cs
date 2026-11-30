using System.ComponentModel;
using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Forms.Administration;

public partial class LibrarianDashboard : Form, ILibrarianDashboardView
{
    private readonly Guna.UI2.WinForms.Guna2DataGridView dgvRecentTransactions;
    private readonly FormDataRefresh _updates;
    private readonly int userID;
    private LibrarianDashboardPresenter? _presenter;
    private Func<int, StudentManagementForm>? _studentManagementFactory;
    private Func<BorrowingForm>? _borrowingFormFactory;
    private Func<ReturnBooks>? _returnBooksFactory;
    private Func<int, BookManagement>? _bookManagementFactory;
    private Func<int, UnavailableBooksForm>? _unavailableBooksFactory;
    private Func<ReceiptForm>? _receiptFormFactory;
    private Func<LeaderboardsForm>? _leaderboardsFactory;
    private enum Destination { Dashboard, Books, Borrowing, Returns, Students, Receipts, Archives, Rankings }
    private readonly Dictionary<Destination, Form> _contentPages = new();
    private Form? _currentContent;
    private Destination _destination;
    private bool _shellClosing;
    private ReturnLoanFilter _requestedLoanFilter;

    public LibrarianDashboard() : this(0, string.Empty) { }

    public LibrarianDashboard(int userID, string fullName)
    {
        InitializeComponent();
        dgvRecentTransactions = transactionsTable.Grid;
        dgvRecentTransactions.CellFormatting += dgvRecentTransactions_CellFormatting;
        this.userID = userID;
        AccessibleName = string.IsNullOrWhiteSpace(fullName)
            ? "Librarian dashboard" : $"Librarian dashboard for {fullName}";
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
        {
            _updates = null!;
            return;
        }
        lblAccountName.Text = string.IsNullOrWhiteSpace(fullName) ? "Library staff" : fullName;
        avatar.Text = string.Concat(lblAccountName.Text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Take(2).Select(word => char.ToUpperInvariant(word[0])));
        dgvRecentTransactions.EnableDoubleBuffering();
        _updates = new FormDataRefresh(this,
            LibraryData.Books | LibraryData.Students | LibraryData.Loans | LibraryData.Activity,
            LoadDashboard, disableContent: false);
    }

    internal void AttachStudentManagementFactory(Func<int, StudentManagementForm> factory) => _studentManagementFactory = factory;
    internal void AttachBorrowingFormFactory(Func<BorrowingForm> factory) => _borrowingFormFactory = factory;
    internal void AttachReturnBooksFactory(Func<ReturnBooks> factory) => _returnBooksFactory = factory;
    internal void AttachBookManagementFactory(Func<int, BookManagement> factory) => _bookManagementFactory = factory;
    internal void AttachUnavailableBooksFactory(Func<int, UnavailableBooksForm> factory) => _unavailableBooksFactory = factory;
    internal void AttachReceiptFormFactory(Func<ReceiptForm> factory) => _receiptFormFactory = factory;
    internal void AttachPresenter(LibrarianDashboardPresenter presenter) => _presenter = presenter;
    internal void AttachLeaderboardsFactory(Func<LeaderboardsForm> factory) => _leaderboardsFactory = factory;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode || WindowState != FormWindowState.Normal) return;
        // DPI scaling can make even a sensible default size exceed a laptop's work area.
        // Fit only the existing top-level window; all content/layout remains designer-defined.
        Rectangle area = Screen.FromControl(this).WorkingArea;
        MinimumSize = new Size(Math.Min(MinimumSize.Width, area.Width), Math.Min(MinimumSize.Height, area.Height));
        if (Width > area.Width || Height > area.Height)
        {
            int width = Math.Min(Width, area.Width);
            int height = Math.Min(Height, area.Height);
            Bounds = new Rectangle(area.Left + (area.Width - width) / 2,
                area.Top + (area.Height - height) / 2, width, height);
        }
    }

    private BookRankingRow[] MostLikedRows => new[] { rankMostLiked1, rankMostLiked2, rankMostLiked3, rankMostLiked4, rankMostLiked5 };
    private BookRankingRow[] MostBorrowedRows => new[] { rankMostBorrowed1, rankMostBorrowed2, rankMostBorrowed3, rankMostBorrowed4, rankMostBorrowed5 };
    private BookRankingRow[] MostViewedRows => new[] { rankMostViewed1, rankMostViewed2, rankMostViewed3, rankMostViewed4, rankMostViewed5 };

    void ILibrarianDashboardView.ShowDashboard(LibrarianDashboardViewModel dashboard)
    {
        using var redraw = new ControlRedrawScope(contentHost);
        statCard0.BindValue(dashboard.TotalBookCopies);
        statCard1.BindValue(dashboard.AvailableCopies);
        statCard2.BindValue(dashboard.OutstandingLoans);
        statCard3.BindValue(dashboard.ActiveAccounts);
        statCard4.BindValue(dashboard.OverdueLoans);
        if (dgvRecentTransactions.DataSource is not List<DashboardTransactionRowViewModel> previous ||
            !previous.Select(row => (row.BorrowID,row.EventTime,row.Action,row.Title,row.Borrower))
                .SequenceEqual(dashboard.RecentTransactions.Select(row => (row.BorrowID,row.EventTime,row.Action,row.Title,row.Borrower))))
            dgvRecentTransactions.DataSource = dashboard.RecentTransactions.ToList();
        lblTransactionsEmpty.Visible = dashboard.RecentTransactions.Count == 0;
        if (lblTransactionsEmpty.Visible) lblTransactionsEmpty.BringToFront();
        lblOverdueCount.Text = dashboard.OverdueLoans == 0 ? "No overdue loans" : $"{dashboard.OverdueLoans:N0} overdue loans";
        lblUpcomingCount.Text = dashboard.DueInNextSevenDays == 0 ? "No returns due in 7 days" : $"{dashboard.DueInNextSevenDays:N0} due in the next 7 days";
        lblLowStockCount.Text = dashboard.LowStockTitles == 0 ? "Stock levels look good" : $"{dashboard.LowStockTitles:N0} low-stock titles";
        lblOverdueHint.Text = dashboard.OverdueLoans == 0 ? "All outstanding loans are on schedule." : "Follow up on past return dates.";
        lblUpcomingHint.Text = "Today through the next seven days.";
        lblLowStockHint.Text = "Active titles with zero or one available copy.";
        iconOverdue.ForeColor = dashboard.OverdueLoans > 0 ? Color.FromArgb(179,38,30) : Color.FromArgb(46, 125, 79);
        statCard4.WarningAccent = dashboard.OverdueLoans > 0;
        statCard4.ValueColor = dashboard.OverdueLoans > 0 ? Color.FromArgb(179,38,30) : Color.FromArgb(128,0,32);
        BindRanking(MostLikedRows, dashboard.MostLiked.Select(book => (book.BookID, book.Title, book.Likes)));
        BindRanking(MostBorrowedRows, dashboard.MostBorrowed.Select(book => (book.BookID, book.Title, book.BorrowCount)));
        BindRanking(MostViewedRows, dashboard.MostViewed.Select(book => (book.BookID, book.Title, book.Views)));
        // This label changes only after every dashboard section has bound successfully.
        lblDashboardStatus.Text = "Updated " + DateTime.Now.ToString("g");
        lblLoadingStatus.Text = "Latest 20 recorded borrow / return events · Data refreshes automatically.";
    }

    private static void BindRanking(BookRankingRow[] rows, IEnumerable<(string ID, string Title, int Count)> records)
    {
        var books = records.Where(book => book.Count > 0).Take(rows.Length).ToArray();
        int maximum = books.Length == 0 ? 0 : books.Max(book => book.Count);
        for (int i = 0; i < rows.Length; i++)
        {
            if (i < books.Length)
            {
                rows[i].Bind(i + 1, books[i].ID, books[i].Title, books[i].Count, maximum);
                rows[i].Visible = true;
            }
            else
            {
                rows[i].Clear(i + 1);
                rows[i].Visible = books.Length == 0 && i == 0;
            }
        }
    }

    private async Task LoadDashboard()
    {
        if (_presenter is null || _currentContent is not null) return;
        Point position = contentHost.AutoScrollPosition;
        // FormDataRefresh handles cancellation, concurrent requests, failures, and grid state.
        // Failed reads retain the last successfully bound values and timestamp.
        lblLoadingStatus.Text = "Loading library overview…";
        try
        {
            await _presenter.LoadAsync(_updates.Token);
            contentHost.AutoScrollPosition = new Point(-position.X, -position.Y);
        }
        catch
        {
            lblLoadingStatus.Text = "Unable to refresh. Last successfully loaded information is retained.";
            throw;
        }
    }

    private async void btnDashboard_Click(object? sender, EventArgs e) => await ShowDestinationAsync(Destination.Dashboard);
    private async void btnRankings_Click(object? sender, EventArgs e) => await ShowDestinationAsync(Destination.Rankings);
    private async void btnOverdue_Click(object? sender, EventArgs e) => await ShowReturnsAsync(ReturnLoanFilter.Overdue);
    private async void btnUpcoming_Click(object? sender, EventArgs e) => await ShowReturnsAsync(ReturnLoanFilter.DueNextSevenDays);

    private async Task ShowReturnsAsync(ReturnLoanFilter filter)
    {
        _requestedLoanFilter = filter;
        await ShowDestinationAsync(Destination.Returns);
    }

    private async Task ShowDestinationAsync(Destination destination)
    {
        if (IsDisposed || Disposing || _shellClosing) return;
        if (_contentPages.Values.Any(page => FormDataRefresh.For(page)?.IsWriting == true))
        {
            MessageBox.Show(this, "Please wait for the current save operation to finish.", "Operation in progress",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        if (destination == _destination && (_currentContent is null || !_currentContent.IsDisposed))
        {
            if (_currentContent is ReturnBooks returns) returns.SetLoanFilter(_requestedLoanFilter);
            if (_currentContent is null)
            {
                contentHost.AutoScrollPosition = Point.Empty;
                if (_updates is not null) await _updates.RefreshAsync();
            }
            else if (FormDataRefresh.For(_currentContent) is { } updates) await updates.RefreshForNavigationAsync();
            return;
        }

        Form? next = null;
        bool reused = false;
        if (destination != Destination.Dashboard)
        {
            reused = _contentPages.TryGetValue(destination, out next) && !next.IsDisposed;
            if (!reused)
            {
                next = destination switch
                {
                    Destination.Books => _bookManagementFactory?.Invoke(userID) ?? new BookManagement(userID),
                    Destination.Borrowing => _borrowingFormFactory?.Invoke() ?? new BorrowingForm(),
                    Destination.Returns => _returnBooksFactory?.Invoke() ?? new ReturnBooks(),
                    Destination.Students => _studentManagementFactory?.Invoke(userID) ?? new StudentManagementForm(userID),
                    Destination.Receipts => _receiptFormFactory?.Invoke() ?? new ReceiptForm(),
                    Destination.Archives => _unavailableBooksFactory?.Invoke(userID) ?? new UnavailableBooksForm(userID),
                    Destination.Rankings => _leaderboardsFactory?.Invoke() ?? new LeaderboardsForm(),
                    _ => throw new ArgumentOutOfRangeException(nameof(destination))
                };
                // Only host the existing form. Its full visual design stays in its
                // Designer file and its configured presenter retains the session.
                next.TopLevel = false;
                next.FormBorderStyle = FormBorderStyle.None;
                next.Dock = DockStyle.Fill;
                next.Margin = Padding.Empty;
                next.ShowInTaskbar = false;
                next.StartPosition = FormStartPosition.Manual;
                _contentPages[destination] = next;
                Form page = next;
                page.FormClosed += async (_, _) =>
                {
                    if (_contentPages.TryGetValue(destination, out var cached) && ReferenceEquals(cached, page))
                        _contentPages.Remove(destination);
                    if (!_shellClosing && !IsDisposed && !Disposing && ReferenceEquals(_currentContent, page))
                        await ShowDestinationAsync(Destination.Dashboard);
                };
            }
        }

        if (next is ReturnBooks returnPage) returnPage.SetLoanFilter(_requestedLoanFilter);
        Control previous = _currentContent is null ? contentHost : _currentContent;
        _currentContent = next;
        _destination = destination;
        mainContentHost.AutoScrollPosition = Point.Empty;
        PageTransitions.Show(mainContentHost, next is null ? contentHost : next, previous);
        UpdateNavigationState(destination);

        if (next is null) { if (_updates is not null) await _updates.RefreshAsync(); }
        else if (reused && FormDataRefresh.For(next) is { } updates) await updates.RefreshForNavigationAsync();
    }

    private void UpdateNavigationState(Destination destination)
    {
        // Guna skips unchanged styles. Do not erase/repaint the entire gradient,
        // brand and account area when only the old/new selection changes.
        var buttons = new[] { btnDashboard, btnManageBooks, btnBorrow, btnReturns, btnStudents, btnReciepts, btnUnavailableBooks };
        var destinations = new[] { Destination.Dashboard, Destination.Books, Destination.Borrowing, Destination.Returns,
            Destination.Students, Destination.Receipts, Destination.Archives };
        for (int i = 0; i < buttons.Length; i++)
        {
            bool selected = destinations[i] == destination;
            buttons[i].FillColor = selected ? Color.FromArgb(255, 249, 242) : Color.Transparent;
            buttons[i].ForeColor = selected ? Color.FromArgb(128, 0, 32) : Color.FromArgb(243, 230, 213);
            buttons[i].HoverState.FillColor = selected ? Color.FromArgb(243, 230, 213) : Color.FromArgb(160, 20, 56);
            buttons[i].HoverState.ForeColor = buttons[i].ForeColor;
        }
        Text = destination switch
        {
            Destination.Books => "Book management",
            Destination.Borrowing => "Borrow books",
            Destination.Returns => "Returns",
            Destination.Students => "Student management",
            Destination.Receipts => "Receipts",
            Destination.Archives => "Removed books",
            Destination.Rankings => "Library leaderboards",
            _ => "Librarian dashboard"
        };
    }

    protected override async void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        if (!_shellClosing && _currentContent is { IsDisposed: false } page && FormDataRefresh.For(page) is { } updates)
            await updates.RefreshForNavigationAsync();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_contentPages.Values.Any(page => FormDataRefresh.For(page)?.IsWriting == true))
        {
            e.Cancel = true;
            MessageBox.Show(this, "Please wait for the current save operation to finish.", "Operation in progress",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        base.OnFormClosing(e);
        _shellClosing = !e.Cancel;
    }

    private void dgvRecentTransactions_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != dgvRecentTransactions.Columns["recentAction"]!.Index || e.Value is not string action) return;
        if (e.CellStyle is not DataGridViewCellStyle style) return;
        bool returned = string.Equals(action, "Returned", StringComparison.OrdinalIgnoreCase);
        style.BackColor = returned ? Color.FromArgb(227, 242, 232) : Color.FromArgb(249, 227, 232);
        style.ForeColor = returned ? Color.FromArgb(46, 125, 79) : Color.FromArgb(128, 0, 32);
        style.SelectionBackColor = Color.FromArgb(249, 227, 232);
        style.SelectionForeColor = style.ForeColor;
    }

    private async void btnManageBooks_Click(object? sender, EventArgs e) => await ShowDestinationAsync(Destination.Books);

    private async void btnStudents_Click(object? sender, EventArgs e) => await ShowDestinationAsync(Destination.Students);

    private async void btnReciepts_Click(object? sender, EventArgs e) => await ShowDestinationAsync(Destination.Receipts);

    private async void btnBorrow_Click(object? sender, EventArgs e) => await ShowDestinationAsync(Destination.Borrowing);

    private async void btnReturns_Click(object? sender, EventArgs e) => await ShowReturnsAsync(ReturnLoanFilter.All);

    private async void btnUnavailableBooks_Click(object? sender, EventArgs e) => await ShowDestinationAsync(Destination.Archives);

    private void btnLogout_Click(object? sender, EventArgs e)
    {
        if (MessageBox.Show(this, "Are you sure you want to logout?", "Logout",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) Close();
    }
}
