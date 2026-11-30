using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Views;

public interface IBookManagementView
{
    string SearchTerm { get; }
    void BindBooks(IReadOnlyList<BookManagementRowViewModel> rows);
    void BindSummary(BookManagementSummaryViewModel summary);
}
