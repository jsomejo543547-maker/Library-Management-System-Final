namespace Library_Management_System_v0._1.Repositories;

public interface ILibrarianDashboardRepository
{
    Task<LibrarianDashboardSnapshot> GetSnapshotAsync(CancellationToken cancellationToken);
}
