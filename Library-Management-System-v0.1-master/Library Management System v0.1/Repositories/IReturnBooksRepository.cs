namespace Library_Management_System_v0._1.Repositories;

public interface IReturnBooksRepository
{
    Task<int> UpdateOverdueStatusesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<ActiveLoan>> FindActiveLoansAsync(CancellationToken cancellationToken);
    Task<bool> UpdateDueDateAsync(int borrowId, DateTime dueDate, CancellationToken cancellationToken);
    Task ReturnAsync(int borrowId, string bookId, CancellationToken cancellationToken);
}
