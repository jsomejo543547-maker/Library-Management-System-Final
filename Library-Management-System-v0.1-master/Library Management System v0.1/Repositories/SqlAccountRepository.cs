using Microsoft.Data.SqlClient;

namespace Library_Management_System_v0._1.Repositories;

/// <summary>ADO.NET implementation for the existing Users table.</summary>
public sealed class SqlAccountRepository : IAccountRepository
{
    public async Task<AuthenticatedAccount?> FindActiveByIdAsync(int userId, CancellationToken cancellationToken)
    {
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand("SELECT UserID, FullName, Role FROM Users WHERE UserID=@ID AND IsActive=1", connection);
        command.Parameters.AddWithValue("@ID", userId);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken)
            ? new AuthenticatedAccount(reader.GetInt32(0), reader.GetString(1), reader.GetString(2)) : null;
    }

    public async Task<AccountCredential?> FindActiveByUsernameAsync(
        string username,
        CancellationToken cancellationToken)
    {
        using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);

        using var command = new SqlCommand(
            "SELECT UserID, FullName, Role, PasswordHash FROM Users WHERE Username = @Username AND IsActive = 1",
            connection);
        command.Parameters.AddWithValue("@Username", username);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            return null;

        return new AccountCredential(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.IsDBNull(3) ? string.Empty : reader.GetString(3));
    }

    public async Task<bool> TryUpgradePasswordHashAsync(
        int userId,
        string oldHash,
        string newHash,
        CancellationToken cancellationToken)
    {
        using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);

        using var command = new SqlCommand(
            "UPDATE Users SET PasswordHash=@NewHash, Password=N'' WHERE UserID=@ID AND PasswordHash=@OldHash AND IsActive=1",
            connection);
        command.Parameters.AddWithValue("@NewHash", newHash);
        command.Parameters.AddWithValue("@OldHash", oldHash);
        command.Parameters.AddWithValue("@ID", userId);

        return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
    }
}
