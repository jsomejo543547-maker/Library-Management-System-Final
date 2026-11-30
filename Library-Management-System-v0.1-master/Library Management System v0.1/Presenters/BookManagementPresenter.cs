namespace Library_Management_System_v0._1.Presenters;

public sealed class BookManagementPresenter(IBookManagementView view, IBookManagementService books)
{
    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        try
        {
            var records = books.GetActiveBooksAsync(view.SearchTerm, cancellationToken);
            var summary = books.GetSummaryAsync(cancellationToken);
            await Task.WhenAll(records, summary);
            view.BindBooks(await records);
            view.BindSummary(await summary);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception ex) { throw new InvalidOperationException("Load Books failed.", ex); }
    }
    public async Task<string> GenerateBookIdAsync(CancellationToken cancellationToken)
    {
        try { return await books.GenerateBookIdAsync(cancellationToken); }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception ex) { throw new InvalidOperationException("Generate Book I D failed.", ex); }
    }
    public async Task AddAsync(Domain.Book book, CancellationToken cancellationToken)
    {
        await books.AddAsync(book, cancellationToken);
        LibraryChanges.Publish(LibraryData.Books);
    }
    public async Task<(Domain.BookUpdateOutcome Outcome, int BorrowedCopies)> UpdateAsync(Domain.Book book, CancellationToken cancellationToken)
    {
        var result = await books.UpdateAsync(book, cancellationToken);
        if (result.Outcome == Domain.BookUpdateOutcome.Updated) LibraryChanges.Publish(LibraryData.Books);
        return result;
    }
    public async Task SetActiveAsync(int actorId, string bookId, bool active, CancellationToken cancellationToken)
    {
        await books.SetActiveAsync(actorId, bookId, active, cancellationToken);
        LibraryChanges.Publish(LibraryData.Books);
    }
}
