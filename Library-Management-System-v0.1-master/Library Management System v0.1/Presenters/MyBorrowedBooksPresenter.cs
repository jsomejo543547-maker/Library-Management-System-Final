namespace Library_Management_System_v0._1.Presenters;

public sealed class MyBorrowedBooksPresenter(IMyBorrowedBooksView view, IMyBorrowedBooksService borrowedBooks)
{
    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        try
        {
            view.BindBorrowings(await borrowedBooks.GetActiveBorrowingsAsync(view.StudentId, cancellationToken));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            throw new InvalidOperationException("Load Borrowed Books failed.", exception);
        }
    }
}
