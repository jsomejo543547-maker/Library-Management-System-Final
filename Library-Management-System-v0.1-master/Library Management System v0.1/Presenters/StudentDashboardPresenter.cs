using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Presenters;

/// <summary>Coordinates catalog requests and reports results through the dashboard view contract.</summary>
public sealed class StudentDashboardPresenter(IStudentDashboardView view, IStudentCatalogService catalog)
{
    public async Task LoadCategoriesAsync(CancellationToken cancellationToken)
    {
        try { view.SetCategories(await catalog.GetCategoriesAsync(cancellationToken)); }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            throw new InvalidOperationException("Load Categories failed.", exception);
        }
    }

    public async Task LoadBooksAsync(CancellationToken cancellationToken)
    {
        try
        {
            IReadOnlyList<BookCatalogItemViewModel> books = await catalog.SearchAsync(
                view.StudentId, view.SearchTerm, view.SelectedCategory, cancellationToken);
            view.ShowBooks(books);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            throw new InvalidOperationException("Load Books failed.", exception);
        }
    }

    public async Task BorrowAsync(string bookId, CancellationToken cancellationToken)
    {
        BorrowOutcome outcome;
        try
        {
            outcome = await catalog.BorrowAsync(view.StudentId, bookId, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            view.ShowBorrowResult(false, ApplicationDiagnostics.FailureMessage(exception, nameof(StudentDashboardPresenter)));
            return;
        }
        if (outcome == BorrowOutcome.Success)
        {
            LibraryChanges.Publish(LibraryData.Loans | LibraryData.Books);
            view.ShowBorrowResult(true, "Book borrowed successfully! It is due in 7 days.");
            return;
        }

        string message = outcome switch
        {
            BorrowOutcome.StudentUnavailable => "This student account is archived or unavailable.",
            BorrowOutcome.AlreadyBorrowed => "You already have this book borrowed.",
            _ => "This book is no longer available."
        };
        view.ShowBorrowResult(false, message);
    }

    public async Task LikeAsync(string bookId, CancellationToken cancellationToken)
    {
        try
        {
            bool liked = await catalog.LikeAsync(view.StudentId, bookId, cancellationToken);
            if (liked) LibraryChanges.Publish(LibraryData.Activity);
            view.ShowLikeResult(liked,
                liked ? "Book liked successfully!" : "You already liked this book.");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            view.ShowLikeResult(false, "Unable to like the book.\n\n" + ApplicationDiagnostics.FailureMessage(exception, nameof(StudentDashboardPresenter)));
        }
    }

    public async Task UnlikeAsync(string bookId, CancellationToken cancellationToken)
    {
        try
        {
            bool removed = await catalog.UnlikeAsync(view.StudentId, bookId, cancellationToken);
            // A concurrent removal should also reload the old local heart state.
            LibraryChanges.Publish(LibraryData.Activity);
            view.ShowLikeResult(true, removed ? "Removed from liked books." : "This book is no longer in your liked books.");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception exception) { view.ShowLikeResult(false, "Unable to remove this like. " + ApplicationDiagnostics.FailureMessage(exception, nameof(StudentDashboardPresenter))); }
    }
}
