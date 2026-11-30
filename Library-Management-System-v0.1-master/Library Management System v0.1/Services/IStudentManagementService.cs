using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Services;

public interface IStudentManagementService
{
    Task<IReadOnlyList<StudentListItemViewModel>> FindStudentsAsync(bool active, string search, CancellationToken cancellationToken);
    Task<bool> AddAsync(string username, string fullName, string password, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(int userId, string username, string fullName, string? password, CancellationToken cancellationToken);
    Task SetActiveAsync(int actorId, int userId, bool active, CancellationToken cancellationToken);
}
