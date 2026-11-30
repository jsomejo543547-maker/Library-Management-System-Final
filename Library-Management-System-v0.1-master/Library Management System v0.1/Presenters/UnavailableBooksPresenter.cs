namespace Library_Management_System_v0._1.Presenters;

public sealed class UnavailableBooksPresenter(IUnavailableBooksView view, IBookManagementService books)
{
    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        try { view.BindBooks(await books.GetArchivedBooksAsync(cancellationToken)); }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception ex) { throw new InvalidOperationException("Load Unavailable Books failed.", ex); }
    }
    public async Task RestoreAsync(int actorId, string bookId, CancellationToken cancellationToken)
    {
        await books.SetActiveAsync(actorId, bookId, true, cancellationToken);
        LibraryChanges.Publish(LibraryData.Books);
    }
}
