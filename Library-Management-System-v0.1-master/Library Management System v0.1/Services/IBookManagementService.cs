using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Services;

public interface IBookManagementService
{
    Task<BookManagementSummaryViewModel> GetSummaryAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<BookManagementRowViewModel>> GetActiveBooksAsync(string search, CancellationToken cancellationToken);
    Task<IReadOnlyList<BookManagementRowViewModel>> GetArchivedBooksAsync(CancellationToken cancellationToken);
    Task<string> GenerateBookIdAsync(CancellationToken cancellationToken);
    Task AddAsync(Book book, CancellationToken cancellationToken);
    Task<(BookUpdateOutcome Outcome, int BorrowedCopies)> UpdateAsync(Book book, CancellationToken cancellationToken);
    Task SetActiveAsync(int actorId, string bookId, bool active, CancellationToken cancellationToken);
}
