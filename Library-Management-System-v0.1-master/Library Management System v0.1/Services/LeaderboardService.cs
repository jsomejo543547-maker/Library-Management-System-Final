using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Services;

public sealed class LeaderboardService(ILeaderboardRepository leaderboards, IAuthorizationService? authorization = null) : ILeaderboardService
{
    private readonly IAuthorizationService access = authorization ?? DeniedAuthorization.Instance;
    public async Task<IReadOnlyList<LeaderboardRowViewModel>> GetMostLikedAsync(CancellationToken cancellationToken)
    {
        await access.RequireAuthenticatedAsync(cancellationToken);
        return await MapAsync(leaderboards.GetMostLikedAsync(cancellationToken));
    }
    public async Task<IReadOnlyList<LeaderboardRowViewModel>> GetMostBorrowedAsync(CancellationToken cancellationToken)
    {
        await access.RequireAuthenticatedAsync(cancellationToken);
        return await MapAsync(leaderboards.GetMostBorrowedAsync(cancellationToken));
    }
    public async Task<IReadOnlyList<LeaderboardRowViewModel>> GetMostViewedAsync(CancellationToken cancellationToken)
    {
        await access.RequireAuthenticatedAsync(cancellationToken);
        return await MapAsync(leaderboards.GetMostViewedAsync(cancellationToken));
    }

    private static async Task<IReadOnlyList<LeaderboardRowViewModel>> MapAsync(Task<IReadOnlyList<LeaderboardEntry>> pending)
    {
        var entries = await pending;
        return entries.Select(entry => new LeaderboardRowViewModel
        {
            Rank = entry.Rank, BookID = entry.BookID, Author = entry.Author, Title = entry.Title, Value = entry.Value
        }).ToList();
    }
}
