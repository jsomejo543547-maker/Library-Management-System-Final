using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Services;

public sealed class MyBorrowedBooksService(IMyBorrowedBooksRepository borrowedBooks, IAuthorizationService? authorization = null) : IMyBorrowedBooksService
{
    private readonly IAuthorizationService access = authorization ?? DeniedAuthorization.Instance;
    public async Task<IReadOnlyList<BorrowedBookRowViewModel>> GetActiveBorrowingsAsync(int studentId, CancellationToken cancellationToken)
    {
        await access.RequireStudentAsync(studentId, cancellationToken);
        var records = await borrowedBooks.FindActiveByStudentAsync(studentId, cancellationToken);
        return records.Select(record => new BorrowedBookRowViewModel
        {
            BorrowID = record.BorrowID,
            BookID = record.BookID,
            Title = record.Title,
            Author = record.Author,
            BorrowDate = record.BorrowDate,
            DueDate = record.DueDate,
            Status = record.Status
        }).ToList();
    }
}
