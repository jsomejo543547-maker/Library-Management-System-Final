namespace Library_Management_System_v0._1.Repositories;

public interface IBookManagementRepository
{
    Task<BookInventoryTotals> GetInventoryTotalsAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<Book>> FindActiveAsync(string search, CancellationToken cancellationToken);
    Task<IReadOnlyList<Book>> FindArchivedAsync(CancellationToken cancellationToken);
    Task<string?> FindLatestGeneratedIdAsync(CancellationToken cancellationToken);
    Task AddAsync(Book book, CancellationToken cancellationToken);
    Task<(BookUpdateOutcome Outcome, int BorrowedCopies)> UpdateInventoryAsync(Book book, CancellationToken cancellationToken);
}
