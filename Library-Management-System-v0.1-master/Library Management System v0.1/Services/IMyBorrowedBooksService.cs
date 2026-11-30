using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Services;

public interface IMyBorrowedBooksService
{
    Task<IReadOnlyList<BorrowedBookRowViewModel>> GetActiveBorrowingsAsync(int studentId, CancellationToken cancellationToken);
}
