using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Services;

public interface ILeaderboardService
{
    Task<IReadOnlyList<LeaderboardRowViewModel>> GetMostLikedAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<LeaderboardRowViewModel>> GetMostBorrowedAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<LeaderboardRowViewModel>> GetMostViewedAsync(CancellationToken cancellationToken);
}
