using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Services;

public sealed class BookManagementService(IBookManagementRepository books, IArchiveService archive, IAuthorizationService? authorization = null) : IBookManagementService
{
    private readonly IAuthorizationService access = authorization ?? DeniedAuthorization.Instance;
    public async Task<BookManagementSummaryViewModel> GetSummaryAsync(CancellationToken cancellationToken)
    {
        await access.RequireStaffAsync(cancellationToken);
        var totals = await books.GetInventoryTotalsAsync(cancellationToken);
        return new BookManagementSummaryViewModel(totals.ActiveTitles, totals.TotalCopies, totals.CopiesOnLoan, totals.ArchivedBooks);
    }

    public async Task<IReadOnlyList<BookManagementRowViewModel>> GetActiveBooksAsync(string search, CancellationToken cancellationToken)
    {
        await access.RequireStaffAsync(cancellationToken);
        return Map(await books.FindActiveAsync(search, cancellationToken));
    }

    public async Task<IReadOnlyList<BookManagementRowViewModel>> GetArchivedBooksAsync(CancellationToken cancellationToken)
    {
        await access.RequireStaffAsync(cancellationToken);
        return Map(await books.FindArchivedAsync(cancellationToken));
    }

    public async Task<string> GenerateBookIdAsync(CancellationToken cancellationToken)
    {
        await access.RequireStaffAsync(cancellationToken);
        string? latest = await books.FindLatestGeneratedIdAsync(cancellationToken);
        if (string.IsNullOrEmpty(latest)) return "MFI001";
        string digits = latest.Length > 3 ? latest[3..] : string.Empty;
        if (int.TryParse(digits, out int number) && number == int.MaxValue)
            throw new BusinessRuleException("The automatic book identifier range is exhausted. Contact your administrator.");
        return int.TryParse(digits, out number) ? "MFI" + (number + 1).ToString("D3") : "MFI001";
    }

    public async Task AddAsync(Book book, CancellationToken cancellationToken)
    {
        await access.RequireStaffAsync(cancellationToken);
        InputValidation.Book(book);
        await books.AddAsync(book, cancellationToken);
    }

    public async Task<(BookUpdateOutcome Outcome, int BorrowedCopies)> UpdateAsync(Book book, CancellationToken cancellationToken)
    {
        await access.RequireStaffAsync(cancellationToken);
        InputValidation.Book(book);
        return await books.UpdateInventoryAsync(book, cancellationToken);
    }

    public async Task SetActiveAsync(int actorId, string bookId, bool active, CancellationToken cancellationToken)
    {
        var actor = await access.RequireStaffAsync(cancellationToken);
        if (actorId != actor.UserID) throw new UnauthorizedAccessException("The archive operation does not match the signed-in account.");
        await archive.SetActiveAsync(actorId, ArchiveEntity.Book, bookId, active, cancellationToken);
    }

    private static IReadOnlyList<BookManagementRowViewModel> Map(IReadOnlyList<Book> books) => books.Select(book => new BookManagementRowViewModel
    {
        BookID = book.BookID, Title = book.Title, Author = book.Author, Category = book.Category,
        Summary = book.Summary, Quantity = book.Quantity, AvailableQuantity = book.AvailableQuantity, Status = book.Status, ArchivedAt = book.ArchivedAt
    }).ToList();
}
