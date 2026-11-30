using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Services;

public sealed class ReceiptService(IReceiptRepository receipts, IAuthorizationService? authorization = null) : IReceiptService
{
    private readonly IAuthorizationService access = authorization ?? DeniedAuthorization.Instance;
    public async Task<IReadOnlyList<ReceiptRecordViewModel>> GetBorrowingRecordsAsync(CancellationToken cancellationToken)
    {
        await access.RequireStaffAsync(cancellationToken);
        return (await receipts.GetBorrowingRecordsAsync(cancellationToken)).Select(Map).ToList();
    }

    public async Task<ReceiptRecordViewModel?> GetReceiptAsync(int borrowId, CancellationToken cancellationToken)
    {
        await access.RequireStaffAsync(cancellationToken);
        if (borrowId <= 0) throw new ArgumentException("Select a valid borrowing record.");
        var receipt = await receipts.GetByBorrowIdAsync(borrowId, cancellationToken);
        return receipt is null ? null : new ReceiptRecordViewModel
        {
            BorrowID = receipt.BorrowID, BookID = receipt.BookID, Title = receipt.Title,
            StudentName = receipt.StudentName, BorrowDate = receipt.BorrowDate,
            DueDate = receipt.DueDate, Status = receipt.Status
        };
    }

    private static ReceiptRecordViewModel Map(BorrowingReceipt receipt) => new()
    {
        BorrowID = receipt.BorrowID, BookID = receipt.BookID, Title = receipt.Title,
        StudentName = receipt.StudentName, BorrowDate = receipt.BorrowDate,
        DueDate = receipt.DueDate, Status = receipt.Status
    };
}
