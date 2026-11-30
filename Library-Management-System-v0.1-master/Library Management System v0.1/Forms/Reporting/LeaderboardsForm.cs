using System.ComponentModel;
using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Forms.Reporting;

public partial class LeaderboardsForm : Form, ILeaderboardView, IStudentContentPage
{
    private readonly FormDataRefresh _updates;
    private readonly LeaderboardRankingRow[] _likedRows;
    private readonly LeaderboardRankingRow[] _borrowedRows;
    private readonly LeaderboardRankingRow[] _viewedRows;
    private LeaderboardPresenter? _presenter;
    public LeaderboardsForm()
    {
        InitializeComponent();
        // Binding helpers belong in code-behind, outside Designer serialization.
        _likedRows = new[] { rankMostLiked1, rankMostLiked2, rankMostLiked3, rankMostLiked4, rankMostLiked5 };
        _borrowedRows = new[] { rankMostBorrowed1, rankMostBorrowed2, rankMostBorrowed3, rankMostBorrowed4, rankMostBorrowed5 };
        _viewedRows = new[] { rankMostViewed1, rankMostViewed2, rankMostViewed3, rankMostViewed4, rankMostViewed5 };
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
        {
            _updates = null!;
            return;
        }
        _updates = new FormDataRefresh(this, LibraryData.Books | LibraryData.Loans | LibraryData.Activity, LoadLeaderboards);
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

    internal void AttachPresenter(LeaderboardPresenter presenter) => _presenter = presenter;
    Task IStudentContentPage.RefreshContentAsync() => _updates?.RefreshAsync() ?? Task.CompletedTask;
    void ILeaderboardView.BindMostLiked(IReadOnlyList<LeaderboardRowViewModel> rows) => BindRows(_likedRows, rows);
    void ILeaderboardView.BindMostBorrowed(IReadOnlyList<LeaderboardRowViewModel> rows) => BindRows(_borrowedRows, rows);
    void ILeaderboardView.BindMostViewed(IReadOnlyList<LeaderboardRowViewModel> rows) => BindRows(_viewedRows, rows);
    private static void BindRows(LeaderboardRankingRow[] controls, IReadOnlyList<LeaderboardRowViewModel> rows)
    {
        int maximum = rows.Count == 0 ? 0 : rows.Max(book => book.Value);
        for (int i = 0; i < controls.Length; i++)
        {
            if (i < rows.Count)
            {
                var book = rows[i];
                string secondary = string.IsNullOrWhiteSpace(book.Author) ? book.BookID : book.BookID + " · " + book.Author;
                controls[i].Bind(book.Rank, secondary, book.Title, book.Value, maximum);
                controls[i].Visible = true;
            }
            else { controls[i].Clear(i + 1); controls[i].Visible = rows.Count == 0 && i == 0; }
        }
    }
    private async Task LoadLeaderboards()
    {
        if (_presenter is not null) await _presenter.LoadAsync(_updates.Token);
    }

}
