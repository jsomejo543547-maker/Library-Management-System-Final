using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Views;

public interface IMyBorrowedBooksView
{
    int StudentId { get; }
    void BindBorrowings(IReadOnlyList<BorrowedBookRowViewModel> records);
}
