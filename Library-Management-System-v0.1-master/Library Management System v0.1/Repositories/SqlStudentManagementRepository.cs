using Microsoft.Data.SqlClient;

namespace Library_Management_System_v0._1.Repositories;

public sealed class SqlStudentManagementRepository : IStudentManagementRepository
{
    public async Task<IReadOnlyList<StudentAccount>> FindStudentsAsync(bool active, string search, CancellationToken cancellationToken)
    {
        const string sql = @"
SELECT u.UserID, u.Username, u.FullName, u.Role,
       (SELECT COUNT(*) FROM BorrowRecords br WHERE br.StudentID=u.UserID AND br.ReturnDate IS NULL AND br.Status IN ('Borrowed','Overdue')) AS Borrowed
FROM Users u
WHERE u.Role='Student' AND u.IsActive=@Active
  AND (@Search='' OR u.Username LIKE @Pattern OR u.FullName LIKE @Pattern)
ORDER BY u.FullName";
        var students = new List<StudentAccount>();
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Active", active);
        command.Parameters.AddWithValue("@Search", search);
        command.Parameters.AddWithValue("@Pattern", "%" + search + "%");
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            students.Add(new StudentAccount
            {
                UserID = Convert.ToInt32(reader["UserID"]),
                Username = Convert.ToString(reader["Username"]) ?? string.Empty,
                FullName = Convert.ToString(reader["FullName"]) ?? string.Empty,
                Role = Convert.ToString(reader["Role"]) ?? "Student",
                Borrowed = Convert.ToInt32(reader["Borrowed"])
            });
        }
        return students;
    }

    public async Task<bool> UsernameExistsAsync(string username, int? exceptUserId, CancellationToken cancellationToken)
    {
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(@"
SELECT COUNT(*) FROM Users
WHERE Username=@Username AND (@ExceptUserID IS NULL OR UserID<>@ExceptUserID)", connection);
        command.Parameters.AddWithValue("@Username", username);
        command.Parameters.AddWithValue("@ExceptUserID", (object?)exceptUserId ?? DBNull.Value);
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) > 0;
    }

    public async Task AddAsync(string username, string fullName, string passwordHash, CancellationToken cancellationToken)
    {
        const string sql = @"
INSERT INTO Users (Username, Password, PasswordHash, FullName, Role)
VALUES (@Username, N'', @PasswordHash, @FullName, 'Student')";
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Username", username);
        command.Parameters.AddWithValue("@PasswordHash", passwordHash);
        command.Parameters.AddWithValue("@FullName", fullName);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task UpdateAsync(int userId, string username, string fullName, string? passwordHash, CancellationToken cancellationToken)
    {
        const string sql = @"
UPDATE Users
SET Username=@Username,
    Password=CASE WHEN @PasswordHash IS NULL THEN Password ELSE N'' END,
    PasswordHash=COALESCE(@PasswordHash, PasswordHash),
    FullName=@FullName
WHERE UserID=@UserID AND Role='Student' AND IsActive=1";
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Username", username);
        command.Parameters.AddWithValue("@PasswordHash", (object?)passwordHash ?? DBNull.Value);
        command.Parameters.AddWithValue("@FullName", fullName);
        command.Parameters.AddWithValue("@UserID", userId);
        if (await command.ExecuteNonQueryAsync(cancellationToken) != 1)
            throw new BusinessRuleException("The selected active student no longer exists. Reload the list.");
    }
}
