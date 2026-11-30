using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Services;

public interface IReturnBooksService
{
    Task<int> UpdateOverdueStatusesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<ActiveLoanRowViewModel>> GetActiveLoansAsync(CancellationToken cancellationToken);
    Task<bool> UpdateDueDateAsync(int borrowId, DateTime dueDate, CancellationToken cancellationToken);
    Task ReturnAsync(int borrowId, string bookId, CancellationToken cancellationToken);
}
