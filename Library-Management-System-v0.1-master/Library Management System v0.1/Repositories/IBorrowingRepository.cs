namespace Library_Management_System_v0._1.Repositories;

public interface IBorrowingRepository
{
    Task<IReadOnlyList<StudentAccount>> FindActiveStudentsAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<Book>> FindAvailableBooksAsync(CancellationToken cancellationToken);
    Task<BorrowingOutcome> BorrowAsync(int studentId, string bookId, DateTime borrowDate, DateTime dueDate, CancellationToken cancellationToken);
}
