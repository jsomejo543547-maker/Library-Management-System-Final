using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Views;

public interface IReceiptView
{
    int? SelectedBorrowId { get; }
    void BindBorrowRecords(IReadOnlyList<ReceiptRecordViewModel> records, int? previousSelection);
}
