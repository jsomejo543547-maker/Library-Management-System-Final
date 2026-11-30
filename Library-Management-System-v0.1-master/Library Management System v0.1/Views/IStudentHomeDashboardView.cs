using Library_Management_System_v0._1.ViewModels;
namespace Library_Management_System_v0._1.Views;
public interface IStudentHomeDashboardView
{
    int StudentId { get; }
    void ShowDashboard(StudentHomeDashboardViewModel dashboard);
}
