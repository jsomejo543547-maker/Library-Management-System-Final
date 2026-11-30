namespace Library_Management_System_v0._1.Presenters;

public sealed class LibrarianDashboardPresenter(ILibrarianDashboardView view, ILibrarianDashboardService dashboard)
{
    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        try { view.ShowDashboard(await dashboard.LoadAsync(cancellationToken)); }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception ex) { throw new InvalidOperationException("Unable to load the dashboard. Check the database connection, then return to this window to try again.", ex); }
    }
}
