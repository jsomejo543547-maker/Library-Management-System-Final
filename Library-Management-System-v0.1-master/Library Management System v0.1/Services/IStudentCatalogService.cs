using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Services;

public interface IStudentCatalogService
{
    Task<IReadOnlyList<string>> GetCategoriesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<BookCatalogItemViewModel>> SearchAsync(
        int studentId, string searchTerm, string? category, CancellationToken cancellationToken);
    Task<BookCatalogItemViewModel?> GetBookDetailsAsync(string bookId, CancellationToken cancellationToken);
    Task RecordViewAsync(int studentId, string bookId, CancellationToken cancellationToken);
    Task<BorrowOutcome> BorrowAsync(int studentId, string bookId, CancellationToken cancellationToken);
    Task<bool> LikeAsync(int studentId, string bookId, CancellationToken cancellationToken);
    Task<bool> UnlikeAsync(int studentId, string bookId, CancellationToken cancellationToken) =>
        Task.FromException<bool>(new NotSupportedException("Unlike is not supported by this catalog."));
}
