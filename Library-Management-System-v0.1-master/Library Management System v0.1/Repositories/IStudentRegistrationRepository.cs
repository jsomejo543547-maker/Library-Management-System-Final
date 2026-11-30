namespace Library_Management_System_v0._1.Repositories;

public interface IStudentRegistrationRepository
{
    Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken);
    Task CreateStudentAsync(string fullName, string username, string passwordHash, CancellationToken cancellationToken);
}
