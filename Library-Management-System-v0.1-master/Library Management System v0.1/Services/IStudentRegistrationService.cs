namespace Library_Management_System_v0._1.Services;

public interface IStudentRegistrationService
{
    Task<bool> RegisterAsync(StudentRegistration registration, CancellationToken cancellationToken);
}
