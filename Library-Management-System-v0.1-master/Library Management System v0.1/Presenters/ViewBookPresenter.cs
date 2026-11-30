namespace Library_Management_System_v0._1.Presenters;

public sealed class ViewBookPresenter(IViewBookView view, IStudentCatalogService catalog)
{
    public async Task LoadAsync(string bookId, CancellationToken cancellationToken)
    {
        try
        {
            var book = await catalog.GetBookDetailsAsync(bookId, cancellationToken);
            if (book is not null)
                view.ShowBookDetails(book.BookID, book.Title, book.Author, book.Category, book.Summary, book.AvailableQuantity, book.Quantity);
            else
                view.ShowBookUnavailable();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            throw new InvalidOperationException("Load Book Details failed.", exception);
        }
    }

    public async Task RecordViewAsync(int bookId, string bookKey, CancellationToken cancellationToken)
    {
        try
        {
            await catalog.RecordViewAsync(bookId, bookKey, cancellationToken);
            LibraryChanges.Publish(LibraryData.Activity);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            throw new InvalidOperationException("Record Book View failed.", exception);
        }
    }
}
