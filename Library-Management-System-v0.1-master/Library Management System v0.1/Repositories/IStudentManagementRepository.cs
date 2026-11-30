namespace Library_Management_System_v0._1.Repositories;

public interface IStudentManagementRepository
{
    Task<IReadOnlyList<StudentAccount>> FindStudentsAsync(bool active, string search, CancellationToken cancellationToken);
    Task<bool> UsernameExistsAsync(string username, int? exceptUserId, CancellationToken cancellationToken);
    Task AddAsync(string username, string fullName, string passwordHash, CancellationToken cancellationToken);
    Task UpdateAsync(int userId, string username, string fullName, string? passwordHash, CancellationToken cancellationToken);
}
