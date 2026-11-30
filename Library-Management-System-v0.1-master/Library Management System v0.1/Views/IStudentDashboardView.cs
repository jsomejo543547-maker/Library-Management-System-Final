using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Views;

public interface IStudentDashboardView
{
    int StudentId { get; }
    string SearchTerm { get; }
    string? SelectedCategory { get; }
    void SetCategories(IReadOnlyList<string> categories);
    void ShowBooks(IReadOnlyList<BookCatalogItemViewModel> books);
    void ShowBorrowResult(bool succeeded, string message);
    void ShowLikeResult(bool succeeded, string message);
}
