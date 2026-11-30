namespace Library_Management_System_v0._1.Domain;

public sealed record LeaderboardEntry(int Rank, string Title, int Value)
{
    public string BookID { get; init; } = string.Empty;
    public string Author { get; init; } = string.Empty;
}
