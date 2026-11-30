using System.ComponentModel;
namespace Library_Management_System_v0._1.Controls;

/// <summary>Static, editable ranking template; runtime binding changes only record values.</summary>
public partial class LeaderboardRankingRow : UserControl
{
    private int rank = 1;
    private static readonly Color Burgundy = Color.FromArgb(128, 0, 32);
    private static readonly Color Cream = Color.FromArgb(243, 230, 213);
    public LeaderboardRankingRow() => InitializeComponent();
    [Category("Appearance"), DefaultValue(1)]
    public int Rank
    {
        get => rank;
        set
        {
            rank = Math.Max(1, value);
            lblRank.Text = rank.ToString();
            rankPanel.FillColor = rank == 1 ? Burgundy : Cream;
            lblRank.ForeColor = rank == 1 ? Color.White : Burgundy;
        }
    }
    public void Bind(int rank, string bookId, string title, int count, int maximumCount)
    {
        Rank = rank;
        lblBookTitle.Text = string.IsNullOrWhiteSpace(title) ? "Untitled book" : title;
        lblBookId.Text = string.IsNullOrWhiteSpace(bookId) ? "ID unavailable" : bookId;
        lblValue.Text = Math.Max(0, count).ToString("N0");
        progressBar.Value = maximumCount <= 0 ? 0
            : Math.Clamp((int)Math.Round((double)Math.Max(0, count) / maximumCount * 100), 0, 100);
        AccessibleName = $"Rank {Rank}: {lblBookTitle.Text}, {lblBookId.Text}, {lblValue.Text}";
    }
    public void Clear(int rank)
    {
        Rank = rank;
        lblBookTitle.Text = "No ranking data";
        lblBookId.Text = string.Empty;
        lblValue.Text = "—";
        progressBar.Value = 0;
        AccessibleName = "No ranking data";
    }
}
