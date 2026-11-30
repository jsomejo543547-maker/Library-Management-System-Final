using System.ComponentModel;
using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Forms.Catalog;

public partial class StudentDashboard : Form, IStudentHomeDashboardView
{
    private readonly int userID;
    private readonly string fullName;
    private readonly FormDataRefresh _updates;
    private StudentHomeDashboardPresenter? _presenter;
    private Func<BookCatalogForm>? _catalogFactory;
    private Func<LikedBooksForm>? _likedBooksFactory;
    private Func<MyBorrowedBooksForm>? _borrowedBooksFactory;
    private Func<LeaderboardsForm>? _leaderboardsFactory;
    private StudentHomeDashboardViewModel? _dashboard;
    private string _loanFilter = "all";
    private readonly Dictionary<int, HomeLoanRow> _loanRows = new();
    private readonly Dictionary<StudentCollectionDestination, Form> _contentPages = new();
    private Form? _currentContent;
    private StudentCollectionDestination _destination = StudentCollectionDestination.Dashboard;
    private bool _shellClosing;

    public StudentDashboard() : this(0, "Student") { }
    public StudentDashboard(int userID, string fullName)
    {
        InitializeComponent();
        this.userID = userID; this.fullName = fullName;
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode) { _updates = null!; return; }
        lblAccountName.Text = fullName;
        string first = fullName.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "Student";
        lblWelcome.Text = $"Welcome back, {first}. Pick up right where you left off.";
        avatar.Text = string.Concat(fullName.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Take(2).Select(word => char.ToUpperInvariant(word[0])));
        lblToday.Text = DateTime.Today.ToString("MMM d, yyyy");
        loanTemplate1.Visible = loanTemplate2.Visible = loanTemplate3.Visible = false;
        likedRow1.Visible = likedRow2.Visible = false;
        lblLoansEmpty.Text = "Loading your loans…"; lblLoansEmpty.Visible = true;
        lblLikedEmpty.Text = "Loading liked books…"; lblLikedEmpty.Visible = true; lblLikedEmpty.BringToFront();
        lblNextTitle.Text = "Loading borrowing records…"; lblNextDays.Text = "—"; lblNextDate.Text = "";
        _updates = new FormDataRefresh(this, LibraryData.Books | LibraryData.Loans | LibraryData.Activity,
            LoadDashboardAsync, disableContent: false);
    }

    internal void AttachPresenter(StudentHomeDashboardPresenter presenter) => _presenter = presenter;
    internal void AttachCatalogFactory(Func<BookCatalogForm> factory) => _catalogFactory = factory;
    internal void AttachLikedBooksFactory(Func<LikedBooksForm> factory) => _likedBooksFactory = factory;
    internal void AttachBorrowedBooksFactory(Func<MyBorrowedBooksForm> factory) => _borrowedBooksFactory = factory;
    internal void AttachLeaderboardsFactory(Func<LeaderboardsForm> factory) => _leaderboardsFactory = factory;
    int IStudentHomeDashboardView.StudentId => userID;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode || WindowState != FormWindowState.Normal) return;
        Rectangle area = Screen.FromControl(this).WorkingArea;
        MinimumSize = new Size(Math.Min(MinimumSize.Width, area.Width), Math.Min(MinimumSize.Height, area.Height));
        if (Width > area.Width || Height > area.Height) Bounds = new Rectangle(area.Location, new Size(Math.Min(Width, area.Width), Math.Min(Height, area.Height)));
    }

    private async Task LoadDashboardAsync()
    {
        if (_presenter is null || _currentContent is not null) return;
        lblToday.Text = DateTime.Today.ToString("MMM d, yyyy");
        lblLoadingStatus.Text = "Loading your library overview…";
        try { await _presenter.LoadAsync(_updates.Token); }
        catch
        {
            lblLoadingStatus.Text = "Unable to refresh. Return to this window to retry.";
            if (_dashboard is null)
            {
                lblLoansEmpty.Text = "Loan information is currently unavailable.";
                lblLikedEmpty.Text = "Liked books are currently unavailable.";
                lblNextTitle.Text = "Borrowing information unavailable";
            }
            throw;
        }
    }

    void IStudentHomeDashboardView.ShowDashboard(StudentHomeDashboardViewModel dashboard)
    {
        using var redraw = new ControlRedrawScope(contentHost);
        Point scroll = contentHost.AutoScrollPosition;
        _dashboard = dashboard;
        statCard0.BindValue(dashboard.CurrentlyBorrowed);statCard1.BindValue(dashboard.DueSoon);
        statCard2.BindValue(dashboard.Overdue);statCard3.BindValue(dashboard.LikedBooks);
        statCard2.WarningAccent = dashboard.Overdue > 0;
        statCard2.ValueColor = dashboard.Overdue > 0 ? Color.FromArgb(179,38,30) : Color.FromArgb(128,0,32);
        statCard2.HintText = dashboard.Overdue > 0 ? "Past their return date" : "You're all caught up";
        BindNextLoan(dashboard);
        BindLoans(dashboard);
        var liked = new[] { likedRow1, likedRow2 };
        for (int i = 0; i < liked.Length; i++)
        {
            liked[i].Visible = i < dashboard.RecentlyLiked.Count;
            if (i < dashboard.RecentlyLiked.Count) liked[i].Bind(dashboard.RecentlyLiked[i]);
        }
        lblLikedEmpty.Text = "No liked books yet. Find a title in the catalog.";
        lblLikedEmpty.Visible = dashboard.RecentlyLiked.Count == 0;
        if (lblLikedEmpty.Visible) lblLikedEmpty.BringToFront();
        lblLoadingStatus.Text = "Updated " + DateTime.Now.ToString("t") + " · Your overview refreshes automatically.";
        contentHost.AutoScrollPosition = new Point(-scroll.X, -scroll.Y);
    }

    private void BindNextLoan(StudentHomeDashboardViewModel data)
    {
        var next = data.NextLoan;
        if (next is null)
        {
            lblNextDays.ForeColor = Color.FromArgb(128,0,32);
            lblNextDays.Text = data.Loans.Count == 0 ? "All clear" : "Check dates";
            lblNextTitle.Text = data.Loans.Count == 0 ? "No books waiting to return" : "Due dates are unavailable";
            lblNextDate.Text = data.Loans.Count == 0 ? "Find your next read in the catalog." : "View your borrowing records.";
            return;
        }
        int days = (next.DueDate.Date - data.Today.Date).Days;
        lblNextDays.Text = days < 0 ? $"{-days}d overdue" : days == 0 ? "Due today" : $"{days} days left";
        lblNextDays.ForeColor = days < 0 ? Color.FromArgb(179, 38, 30) : Color.FromArgb(128, 0, 32);
        lblNextTitle.Text = next.Title;
        lblNextDate.Text = "Due " + next.DueDate.ToString("MMM d, yyyy");
    }

    private void BindLoans(StudentHomeDashboardViewModel data)
    {
        loanTemplate1.Visible = loanTemplate2.Visible = loanTemplate3.Visible = false;
        var ids = data.Loans.Select(loan => loan.BorrowID).ToHashSet();
        flowLoans.SuspendLayout();
        try
        {
            foreach (int id in _loanRows.Keys.Where(id => !ids.Contains(id)).ToArray())
            {
                var row = _loanRows[id];flowLoans.Controls.Remove(row);row.Dispose();_loanRows.Remove(id);
            }
            int index = 3;
            foreach (var loan in data.Loans.OrderBy(loan => loan.DueDate).ThenBy(loan => loan.BorrowID))
            {
                if (!_loanRows.TryGetValue(loan.BorrowID, out var row))
                {
                    row = new HomeLoanRow { Margin = new Padding(0), Visible = false };
                    // Inherited scaling handles static children. Rows added after the parent
                    // has scaled must adopt the same scale as their existing Designer template.
                    float scale = (float)loanTemplate1.Height / row.Height;
                    if (Math.Abs(scale - 1F) > 0.01F) row.Scale(new SizeF(scale,scale));
                    row.Height = loanTemplate1.Height;
                    _loanRows.Add(loan.BorrowID,row);flowLoans.Controls.Add(row);
                }
                row.Bind(loan,data.Today);
                if (flowLoans.Controls.GetChildIndex(row) != index) flowLoans.Controls.SetChildIndex(row,index);
                index++;
            }
            ApplyLoanFilter();
        }
        finally { flowLoans.ResumeLayout(true); }
        ResizeLoanRows();
    }

    private void ApplyLoanFilter()
    {
        if (_dashboard is null) return;
        int count = 0;
        foreach (var loan in _dashboard.Loans)
        {
            bool visible = _loanFilter == "all" || (_loanFilter == "soon" ? DashboardLoanTiming.IsDueSoon(loan.DueDate,_dashboard.Today) : DashboardLoanTiming.IsOverdue(loan.DueDate,_dashboard.Today));
            _loanRows[loan.BorrowID].Visible = visible;
            if (visible) count++;
        }
        lblLoansEmpty.Text = _loanFilter == "soon" ? "No loans are due today or in the next 2 days." : _loanFilter == "overdue" ? "You have no overdue books." : "You have no active loans right now.";
        lblLoansEmpty.Visible = count == 0;
        if (count == 0) lblLoansEmpty.BringToFront();
        foreach (var button in loanFilters.Controls.OfType<Guna.UI2.WinForms.Guna2Button>())
        {
            bool active = (string?)button.Tag == _loanFilter;
            button.FillColor = active ? Color.FromArgb(128,0,32) : Color.FromArgb(255,249,242);
            button.ForeColor = active ? Color.White : Color.FromArgb(128,0,32);
            button.HoverState.FillColor = active ? Color.FromArgb(160,20,56) : Color.FromArgb(243,230,213);
            button.HoverState.ForeColor = button.ForeColor;
        }
    }

    private void loanFilter_Click(object? sender, EventArgs e)
    {
        if (sender is not Control { Tag: string filter }) return;
        _loanFilter = filter;
        flowLoans.SuspendLayout();try { ApplyLoanFilter(); } finally { flowLoans.ResumeLayout(true); }
    }
    private void flowLoans_SizeChanged(object? sender, EventArgs e) => ResizeLoanRows();
    private void ResizeLoanRows()
    {
        if (flowLoans is null) return;
        int width = Math.Max(1, flowLoans.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - flowLoans.Padding.Horizontal);
        foreach (var row in flowLoans.Controls.OfType<HomeLoanRow>()) if (row.Width != width) row.Width = width;
    }

    private async void btnCatalog_Click(object? sender,EventArgs e) => await ShowDestinationAsync(StudentCollectionDestination.Catalog);
    private async void btnLiked_Click(object? sender,EventArgs e) => await ShowDestinationAsync(StudentCollectionDestination.LikedBooks);
    private async void btnMyLoans_Click(object? sender,EventArgs e) => await ShowDestinationAsync(StudentCollectionDestination.Loans);
    private async void btnLeaderboards_Click(object? sender,EventArgs e) => await ShowDestinationAsync(StudentCollectionDestination.Leaderboards);
    private async void btnDashboard_Click(object? sender,EventArgs e) => await ShowDestinationAsync(StudentCollectionDestination.Dashboard);

    private async Task ShowDestinationAsync(StudentCollectionDestination destination)
    {
        if (IsDisposed || _shellClosing) return;
        if (destination == StudentCollectionDestination.Logout) { btnLogout_Click(this,EventArgs.Empty); return; }
        if (destination == _destination)
        {
            if (destination == StudentCollectionDestination.Dashboard) contentHost.AutoScrollPosition = Point.Empty;
            return;
        }

        Form? next = null;
        bool reused = false;
        if (destination != StudentCollectionDestination.Dashboard)
        {
            reused = _contentPages.TryGetValue(destination,out next) && !next.IsDisposed;
            if (!reused)
            {
                next = destination switch
                {
                    StudentCollectionDestination.Catalog => _catalogFactory?.Invoke() ?? new BookCatalogForm(userID,fullName),
                    StudentCollectionDestination.LikedBooks => _likedBooksFactory?.Invoke() ?? new LikedBooksForm(userID,fullName),
                    StudentCollectionDestination.Loans => _borrowedBooksFactory?.Invoke() ?? new MyBorrowedBooksForm(userID),
                    StudentCollectionDestination.Leaderboards => _leaderboardsFactory?.Invoke() ?? new LeaderboardsForm(),
                    _ => throw new ArgumentOutOfRangeException(nameof(destination))
                };
                // Preserve the existing forms/presenters; the Designer owns every permanent visual.
                next.TopLevel = false;
                next.FormBorderStyle = FormBorderStyle.None;
                next.MinimumSize = Size.Empty;
                next.Dock = DockStyle.Fill;
                next.Margin = Padding.Empty;
                next.ShowInTaskbar = false;
                _contentPages[destination] = next;
                if (next is StudentCollectionForm collection)
                    collection.NavigationRequested += async (_,args) => await ShowDestinationAsync(args.Destination);
                Form page = next;
                page.FormClosed += async (_,_) =>
                {
                    _contentPages.Remove(destination);
                    if (!_shellClosing && !IsDisposed && ReferenceEquals(_currentContent,page))
                        await ShowDestinationAsync(StudentCollectionDestination.Dashboard);
                };
            }
        }

        Control previous = _currentContent is null ? contentHost : _currentContent;
        _currentContent = next;
        _destination = destination;
        PageTransitions.Show(mainContentHost, next is null ? contentHost : next, previous);
        UpdateNavigationState(destination);

        if (next is null) { if (_updates is not null) await _updates.RefreshAsync(); }
        else if (reused && next is IStudentContentPage content) await content.RefreshContentAsync();
    }

    private void UpdateNavigationState(StudentCollectionDestination destination)
    {
        // Guna skips unchanged styles. Keep the gradient, brand and account area
        // intact when only the old/new navigation selection changes.
        var buttons = new[] { btnDashboard,btnCatalog,btnMyLoans,btnLiked,btnLeaderboards };
        var destinations = new[] { StudentCollectionDestination.Dashboard,StudentCollectionDestination.Catalog,
            StudentCollectionDestination.Loans,StudentCollectionDestination.LikedBooks,StudentCollectionDestination.Leaderboards };
        for (int i=0;i<buttons.Length;i++)
        {
            bool selected=destinations[i]==destination;
            buttons[i].FillColor=selected?Color.FromArgb(255,249,242):Color.Transparent;
            buttons[i].ForeColor=selected?Color.FromArgb(128,0,32):Color.FromArgb(243,230,213);
            buttons[i].HoverState.FillColor=selected?Color.FromArgb(243,230,213):Color.FromArgb(160,20,56);
            buttons[i].HoverState.ForeColor=buttons[i].ForeColor;
        }
        Text=destination switch
        {
            StudentCollectionDestination.Catalog=>"Book catalog",
            StudentCollectionDestination.LikedBooks=>"Liked books",
            StudentCollectionDestination.Loans=>"My borrowed books",
            StudentCollectionDestination.Leaderboards=>"Library leaderboards",
            _=>"Student dashboard"
        };
    }

    protected override async void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        if (!_shellClosing && _currentContent is IStudentContentPage content) await content.RefreshContentAsync();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_contentPages.Values.OfType<StudentCollectionForm>().Any(page=>page.HasPendingWrite))
        {
            e.Cancel=true;
            MessageBox.Show(this,"Please wait for the current save operation to finish.","Operation in progress",MessageBoxButtons.OK,MessageBoxIcon.Information);
            return;
        }
        base.OnFormClosing(e);
        _shellClosing=!e.Cancel;
    }
    private void btnLogout_Click(object? sender,EventArgs e)
    {
        if(MessageBox.Show(this,"Are you sure you want to logout?","Logout",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes) Close();
    }
}
