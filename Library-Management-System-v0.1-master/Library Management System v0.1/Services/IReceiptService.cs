using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Services;

public interface IReceiptService
{
    Task<IReadOnlyList<ReceiptRecordViewModel>> GetBorrowingRecordsAsync(CancellationToken cancellationToken);
    Task<ReceiptRecordViewModel?> GetReceiptAsync(int borrowId, CancellationToken cancellationToken);
}
