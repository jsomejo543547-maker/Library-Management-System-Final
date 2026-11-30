using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Services;

public sealed class BorrowingService(IBorrowingRepository borrowing, IAuthorizationService? authorization = null) : IBorrowingService
{
    private readonly IAuthorizationService access = authorization ?? DeniedAuthorization.Instance;
    public async Task<IReadOnlyList<StudentChoiceViewModel>> GetStudentsAsync(CancellationToken cancellationToken)
    {
        await access.RequireStaffAsync(cancellationToken);
        return (await borrowing.FindActiveStudentsAsync(cancellationToken)).Select(s => new StudentChoiceViewModel { UserID = s.UserID, FullName = s.FullName, CurrentLoans = s.Borrowed }).ToList();
    }

    public async Task<IReadOnlyList<BookChoiceViewModel>> GetBooksAsync(CancellationToken cancellationToken)
    {
        await access.RequireStaffAsync(cancellationToken);
        return (await borrowing.FindAvailableBooksAsync(cancellationToken)).Select(b => new BookChoiceViewModel { BookID = b.BookID, Title = b.Title, Author = b.Author, Category = b.Category, Quantity = b.Quantity, AvailableQuantity = b.AvailableQuantity }).ToList();
    }

    public async Task<BorrowingOutcome> BorrowAsync(int studentId, string bookId, DateTime dueDate, CancellationToken cancellationToken)
    {
        await access.RequireStaffAsync(cancellationToken);
        if (studentId <= 0) throw new ArgumentException("Please select a student.", nameof(studentId));
        if (string.IsNullOrWhiteSpace(bookId)) throw new ArgumentException("Please select a book.", nameof(bookId));
        InputValidation.Text(bookId, 50, "Book ID");
        InputValidation.DueDate(dueDate);
        return await borrowing.BorrowAsync(studentId, bookId, DateTime.Now, dueDate.Date, cancellationToken);
    }
}
