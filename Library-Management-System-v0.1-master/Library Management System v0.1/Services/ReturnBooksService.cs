using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Services;

public sealed class ReturnBooksService(IReturnBooksRepository returns, IAuthorizationService? authorization = null) : IReturnBooksService
{
    private readonly IAuthorizationService access = authorization ?? DeniedAuthorization.Instance;
    public async Task<int> UpdateOverdueStatusesAsync(CancellationToken cancellationToken)
    {
        await access.RequireStaffAsync(cancellationToken);
        return await returns.UpdateOverdueStatusesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ActiveLoanRowViewModel>> GetActiveLoansAsync(CancellationToken cancellationToken)
    {
        await access.RequireStaffAsync(cancellationToken);
        return (await returns.FindActiveLoansAsync(cancellationToken)).Select(row => new ActiveLoanRowViewModel
        {
            BorrowID = row.BorrowID, BookID = row.BookID, Title = row.Title, StudentID = row.StudentID,
            StudentName = row.StudentName, BorrowDate = row.BorrowDate, DueDate = row.DueDate,
            ReturnDate = row.ReturnDate, Status = row.Status
        }).ToList();
    }

    public async Task<bool> UpdateDueDateAsync(int borrowId, DateTime dueDate, CancellationToken cancellationToken)
    {
        await access.RequireStaffAsync(cancellationToken);
        if (borrowId <= 0) throw new ArgumentException("Select a valid borrowing record.");
        InputValidation.DueDate(dueDate);
        return await returns.UpdateDueDateAsync(borrowId, dueDate.Date, cancellationToken);
    }

    public async Task ReturnAsync(int borrowId, string bookId, CancellationToken cancellationToken)
    {
        await access.RequireStaffAsync(cancellationToken);
        if (borrowId <= 0) throw new ArgumentException("Select a valid borrowing record.");
        InputValidation.Text(bookId, 50, "Book ID");
        await returns.ReturnAsync(borrowId, bookId, cancellationToken);
    }
}
