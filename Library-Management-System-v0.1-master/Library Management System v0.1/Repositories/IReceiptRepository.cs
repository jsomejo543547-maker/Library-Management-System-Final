namespace Library_Management_System_v0._1.Repositories;

public interface IReceiptRepository
{
    Task<IReadOnlyList<BorrowingReceipt>> GetBorrowingRecordsAsync(CancellationToken cancellationToken);
    Task<BorrowingReceipt?> GetByBorrowIdAsync(int borrowId, CancellationToken cancellationToken);
}
