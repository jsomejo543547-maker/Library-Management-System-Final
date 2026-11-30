namespace Library_Management_System_v0._1.Presenters;

public sealed class BorrowingPresenter(IBorrowingView view, IBorrowingService borrowing)
{
    public async Task LoadStudentsAsync(CancellationToken cancellationToken)
    {
        try { view.BindStudents(await borrowing.GetStudentsAsync(cancellationToken)); }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception ex) { throw new InvalidOperationException("Load Students failed.", ex); }
    }

    public async Task LoadBooksAsync(CancellationToken cancellationToken)
    {
        try { view.BindBooks(await borrowing.GetBooksAsync(cancellationToken)); }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception ex) { throw new InvalidOperationException("Load Books failed.", ex); }
    }

    public async Task<BorrowingOutcome> BorrowAsync(int studentId, string bookId, DateTime dueDate, CancellationToken cancellationToken)
    {
        BorrowingOutcome result = await borrowing.BorrowAsync(studentId, bookId, dueDate, cancellationToken);
        if (result == BorrowingOutcome.Success) LibraryChanges.Publish(LibraryData.Loans | LibraryData.Books);
        return result;
    }
}
