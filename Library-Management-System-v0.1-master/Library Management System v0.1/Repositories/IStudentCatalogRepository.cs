namespace Library_Management_System_v0._1.Repositories;

public interface IStudentCatalogRepository
{
    Task<IReadOnlyList<string>> GetActiveCategoriesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<Book>> SearchActiveBooksAsync(
        int studentId, string searchTerm, string? category, CancellationToken cancellationToken);
    Task<Book?> FindActiveBookByIdAsync(string bookId, CancellationToken cancellationToken);
    Task RecordViewAsync(int studentId, string bookId, CancellationToken cancellationToken);
    Task<BorrowOutcome> BorrowAsync(
        int studentId, string bookId, DateTime borrowedAt, DateTime dueAt, CancellationToken cancellationToken);
    Task<bool> TryLikeAsync(int studentId, string bookId, CancellationToken cancellationToken);
    Task<bool> TryUnlikeAsync(int studentId, string bookId, CancellationToken cancellationToken) =>
        Task.FromException<bool>(new NotSupportedException("Unlike is not supported by this repository."));
}
