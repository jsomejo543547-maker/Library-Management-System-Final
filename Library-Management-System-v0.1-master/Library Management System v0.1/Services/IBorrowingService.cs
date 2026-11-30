using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Services;

public interface IBorrowingService
{
    Task<IReadOnlyList<StudentChoiceViewModel>> GetStudentsAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<BookChoiceViewModel>> GetBooksAsync(CancellationToken cancellationToken);
    Task<BorrowingOutcome> BorrowAsync(int studentId, string bookId, DateTime dueDate, CancellationToken cancellationToken);
}
