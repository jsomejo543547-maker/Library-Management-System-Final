using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Views;

public interface IBorrowingView
{
    void BindStudents(IReadOnlyList<StudentChoiceViewModel> students);
    void BindBooks(IReadOnlyList<BookChoiceViewModel> books);
}
