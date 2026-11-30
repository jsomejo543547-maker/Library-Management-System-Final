using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Services;

public interface ILibrarianDashboardService
{
    Task<LibrarianDashboardViewModel> LoadAsync(CancellationToken cancellationToken);
}
