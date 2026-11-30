namespace Library_Management_System_v0._1.Presenters;

public sealed class LeaderboardPresenter(ILeaderboardView view, ILeaderboardService leaderboards)
{
    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Task.WhenAll(
                LoadLikedAsync(cancellationToken),
                LoadBorrowedAsync(cancellationToken),
                LoadViewedAsync(cancellationToken));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            throw new InvalidOperationException("Unable to load leaderboards.", exception);
        }
    }

    private async Task LoadLikedAsync(CancellationToken cancellationToken) =>
        view.BindMostLiked(await leaderboards.GetMostLikedAsync(cancellationToken));
    private async Task LoadBorrowedAsync(CancellationToken cancellationToken) =>
        view.BindMostBorrowed(await leaderboards.GetMostBorrowedAsync(cancellationToken));
    private async Task LoadViewedAsync(CancellationToken cancellationToken) =>
        view.BindMostViewed(await leaderboards.GetMostViewedAsync(cancellationToken));
}
