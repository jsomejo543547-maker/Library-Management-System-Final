namespace Library_Management_System_v0._1.Repositories;

public interface ILeaderboardRepository
{
    Task<IReadOnlyList<LeaderboardEntry>> GetMostLikedAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<LeaderboardEntry>> GetMostBorrowedAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<LeaderboardEntry>> GetMostViewedAsync(CancellationToken cancellationToken);
}
