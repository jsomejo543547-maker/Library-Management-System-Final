using Library_Management_System_v0._1.ViewModels;
namespace Library_Management_System_v0._1.Services;
public interface IStudentHomeDashboardService
{
    Task<StudentHomeDashboardViewModel> LoadAsync(int studentId, DateTime today, CancellationToken token);
}
