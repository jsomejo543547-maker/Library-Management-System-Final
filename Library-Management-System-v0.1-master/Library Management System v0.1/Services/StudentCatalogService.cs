using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Services;

/// <summary>Student catalog use cases and mapping from domain books to display models.</summary>
public sealed class StudentCatalogService(IStudentCatalogRepository catalog, IAuthorizationService? authorization = null) : IStudentCatalogService
{
    private readonly IAuthorizationService access = authorization ?? DeniedAuthorization.Instance;
    public async Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken cancellationToken)
    {
        await access.RequireAuthenticatedAsync(cancellationToken);
        return await catalog.GetActiveCategoriesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<BookCatalogItemViewModel>> SearchAsync(
        int studentId, string searchTerm, string? category, CancellationToken cancellationToken)
    {
        await access.RequireStudentAsync(studentId, cancellationToken);
        IReadOnlyList<Book> books = await catalog.SearchActiveBooksAsync(
            studentId, searchTerm, category, cancellationToken);
        return books.Select(book => new BookCatalogItemViewModel
        {
            BookID = book.BookID,
            Title = book.Title,
            Author = book.Author,
            Category = book.Category,
            Summary = book.Summary,
            Quantity = book.Quantity,
            AvailableQuantity = book.AvailableQuantity,
            Likes = book.Likes,
            Views = book.Views,
            IsLiked = book.IsLiked
        }).ToList();
    }

    public async Task<BorrowOutcome> BorrowAsync(int studentId, string bookId, CancellationToken cancellationToken)
    {
        await access.RequireStudentAsync(studentId, cancellationToken);
        InputValidation.Text(bookId, 50, "Book ID");
        return await catalog.BorrowAsync(studentId, bookId, DateTime.Now, DateTime.Today.AddDays(7), cancellationToken);
    }

    public async Task<BookCatalogItemViewModel?> GetBookDetailsAsync(string bookId, CancellationToken cancellationToken)
    {
        await access.RequireAuthenticatedAsync(cancellationToken);
        InputValidation.Text(bookId, 50, "Book ID");
        Book? book = await catalog.FindActiveBookByIdAsync(bookId, cancellationToken);
        if (book is null) return null;
        return new BookCatalogItemViewModel
        {
            BookID = book.BookID,
            Title = book.Title,
            Author = book.Author,
            Category = book.Category,
            Summary = book.Summary,
            Quantity = book.Quantity,
            AvailableQuantity = book.AvailableQuantity
        };
    }

    public async Task RecordViewAsync(int studentId, string bookId, CancellationToken cancellationToken)
    {
        await access.RequireStudentAsync(studentId, cancellationToken);
        InputValidation.Text(bookId, 50, "Book ID");
        await catalog.RecordViewAsync(studentId, bookId, cancellationToken);
    }

    public async Task<bool> LikeAsync(int studentId, string bookId, CancellationToken cancellationToken)
    {
        await access.RequireStudentAsync(studentId, cancellationToken);
        InputValidation.Text(bookId, 50, "Book ID");
        return await catalog.TryLikeAsync(studentId, bookId, cancellationToken);
    }
    public async Task<bool> UnlikeAsync(int studentId, string bookId, CancellationToken cancellationToken)
    {
        await access.RequireStudentAsync(studentId, cancellationToken);
        InputValidation.Text(bookId, 50, "Book ID");
        return await catalog.TryUnlikeAsync(studentId, bookId, cancellationToken);
    }
}

