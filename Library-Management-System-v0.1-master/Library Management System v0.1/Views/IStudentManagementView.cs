using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Views;

public interface IStudentManagementView
{
    bool ShowArchived { get; }
    string SearchTerm { get; }
    void BindStudents(IReadOnlyList<StudentListItemViewModel> students);
}
