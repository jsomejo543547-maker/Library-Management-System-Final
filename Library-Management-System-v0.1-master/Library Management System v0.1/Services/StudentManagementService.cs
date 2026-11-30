using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Services;

public sealed class StudentManagementService(
    IStudentManagementRepository students, IArchiveService archive, IAuthorizationService? authorization = null) : IStudentManagementService
{
    private readonly IAuthorizationService access = authorization ?? DeniedAuthorization.Instance;
    public async Task<IReadOnlyList<StudentListItemViewModel>> FindStudentsAsync(
        bool active, string search, CancellationToken cancellationToken)
    {
        await access.RequireStaffAsync(cancellationToken);
        IReadOnlyList<StudentAccount> data = await students.FindStudentsAsync(active, search, cancellationToken);
        return data.Select(student => new StudentListItemViewModel
        {
            UserID = student.UserID,
            Username = student.Username,
            FullName = student.FullName,
            Role = student.Role,
            Borrowed = student.Borrowed
        }).ToList();
    }

    public async Task<bool> AddAsync(string username, string fullName, string password, CancellationToken cancellationToken)
    {
        await access.RequireStaffAsync(cancellationToken);
        username = InputValidation.Text(username, 100, "Username");
        fullName = InputValidation.Text(fullName, 200, "Full name");
        InputValidation.Password(password);
        if (await students.UsernameExistsAsync(username, null, cancellationToken)) return false;
        string passwordHash = await PasswordSecurity.HashAsync(password, cancellationToken);
        try { await students.AddAsync(username, fullName, passwordHash, cancellationToken); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number is 2601 or 2627) { return false; }
        return true;
    }

    public async Task<bool> UpdateAsync(int userId, string username, string fullName, string? password, CancellationToken cancellationToken)
    {
        await access.RequireStaffAsync(cancellationToken);
        if (userId <= 0) throw new ArgumentException("Select a valid student.");
        username = InputValidation.Text(username, 100, "Username");
        fullName = InputValidation.Text(fullName, 200, "Full name");
        if (password is not null && password.Length > 0) InputValidation.Password(password);
        if (await students.UsernameExistsAsync(username, userId, cancellationToken)) return false;
        string? passwordHash = string.IsNullOrEmpty(password)
            ? null
            : await PasswordSecurity.HashAsync(password, cancellationToken);
        try { await students.UpdateAsync(userId, username, fullName, passwordHash, cancellationToken); }
        catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number is 2601 or 2627) { return false; }
        return true;
    }

    public async Task SetActiveAsync(int actorId, int userId, bool active, CancellationToken cancellationToken)
    {
        var actor = await access.RequireStaffAsync(cancellationToken);
        if (actorId != actor.UserID) throw new UnauthorizedAccessException("The archive operation does not match the signed-in account.");
        await archive.SetActiveAsync(actorId, ArchiveEntity.Student, userId, active, cancellationToken);
    }
}
