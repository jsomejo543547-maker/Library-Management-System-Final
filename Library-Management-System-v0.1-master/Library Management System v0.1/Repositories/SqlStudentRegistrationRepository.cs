using Microsoft.Data.SqlClient;

namespace Library_Management_System_v0._1.Repositories;

public sealed class SqlStudentRegistrationRepository : IStudentRegistrationRepository
{
    public async Task<bool> UsernameExistsAsync(string username, CancellationToken cancellationToken)
    {
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Username=@Username", connection);
        command.Parameters.AddWithValue("@Username", username);
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)) > 0;
    }

    public async Task CreateStudentAsync(
        string fullName, string username, string passwordHash, CancellationToken cancellationToken)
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
}
