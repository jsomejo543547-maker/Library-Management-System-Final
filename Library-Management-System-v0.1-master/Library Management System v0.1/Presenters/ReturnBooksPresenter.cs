namespace Library_Management_System_v0._1.Presenters;

public sealed class ReturnBooksPresenter(IReturnBooksView view, IReturnBooksService returns)
{
    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        try
        {
            if (await returns.UpdateOverdueStatusesAsync(cancellationToken) > 0)
                LibraryChanges.Publish(LibraryData.Loans);
            view.BindBorrowRecords(await returns.GetActiveLoansAsync(cancellationToken));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            throw new InvalidOperationException("Load Borrow Records failed.", exception);
        }
    }

    public async Task<bool> UpdateDueDateAsync(int borrowId, DateTime dueDate, CancellationToken cancellationToken)
    {
        bool updated = await returns.UpdateDueDateAsync(borrowId, dueDate, cancellationToken);
        if (updated) LibraryChanges.Publish(LibraryData.Loans);
        return updated;
    }

    public async Task ReturnAsync(int borrowId, string bookId, CancellationToken cancellationToken)
    {
        await returns.ReturnAsync(borrowId, bookId, cancellationToken);
        LibraryChanges.Publish(LibraryData.Loans | LibraryData.Books);
    }
}
