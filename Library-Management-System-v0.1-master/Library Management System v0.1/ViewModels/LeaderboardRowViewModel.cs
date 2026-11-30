namespace Library_Management_System_v0._1.ViewModels;

public sealed class LeaderboardRowViewModel
{
    public int Rank { get; init; }
    public string BookID { get; init; } = string.Empty;
    public string Author { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public int Value { get; init; }
}
