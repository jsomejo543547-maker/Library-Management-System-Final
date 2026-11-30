using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Views;

public interface IReturnBooksView
{
    void BindBorrowRecords(IReadOnlyList<ActiveLoanRowViewModel> rows);
}
