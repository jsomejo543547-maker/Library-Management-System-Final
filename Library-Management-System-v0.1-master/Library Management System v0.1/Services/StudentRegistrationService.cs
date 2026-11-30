namespace Library_Management_System_v0._1.Services;

public sealed class StudentRegistrationService(IStudentRegistrationRepository students) : IStudentRegistrationService
{
    public async Task<bool> RegisterAsync(StudentRegistration registration, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(registration);
        string username = InputValidation.Text(registration.Username, 100, "Username");
        string fullName = InputValidation.Text(registration.FullName, 200, "Full name");
        InputValidation.Password(registration.Password);
        if (await students.UsernameExistsAsync(username, cancellationToken)) return false;
        string hash = await PasswordSecurity.HashAsync(registration.Password, cancellationToken);
        try { await students.CreateStudentAsync(fullName, username, hash, cancellationToken); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number is 2601 or 2627) { return false; }
        return true;
    }
}
