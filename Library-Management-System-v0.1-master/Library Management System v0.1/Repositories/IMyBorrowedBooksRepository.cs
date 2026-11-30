namespace Library_Management_System_v0._1.Repositories;

public interface IMyBorrowedBooksRepository
{
    Task<IReadOnlyList<BorrowedBook>> FindActiveByStudentAsync(int studentId, CancellationToken cancellationToken);
}
