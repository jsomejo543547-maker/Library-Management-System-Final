using Microsoft.Data.SqlClient;

namespace Library_Management_System_v0._1.Repositories;

public sealed class SqlReceiptRepository : IReceiptRepository
{
    private const string SelectSql = @"SELECT br.BorrowID, b.BookID, b.Title, u.FullName,
br.BorrowDate, br.DueDate, br.Status
FROM BorrowRecords br
INNER JOIN Books b ON br.BookID = b.BookID
INNER JOIN Users u ON br.StudentID = u.UserID";

    public async Task<IReadOnlyList<BorrowingReceipt>> GetBorrowingRecordsAsync(CancellationToken cancellationToken)
    {
        var records = new List<BorrowingReceipt>();
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(SelectSql + " ORDER BY br.BorrowDate DESC", connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken)) records.Add(Map(reader));
        return records;
    }

    public async Task<BorrowingReceipt?> GetByBorrowIdAsync(int borrowId, CancellationToken cancellationToken)
    {
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(SelectSql + " WHERE br.BorrowID = @BorrowID", connection);
        command.Parameters.AddWithValue("@BorrowID", borrowId);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? Map(reader) : null;
    }

    private static BorrowingReceipt Map(SqlDataReader reader) => new()
    {
        BorrowID = Convert.ToInt32(reader["BorrowID"]),
        BookID = Convert.ToString(reader["BookID"]) ?? string.Empty,
        Title = Convert.ToString(reader["Title"]) ?? string.Empty,
        StudentName = Convert.ToString(reader["FullName"]) ?? string.Empty,
        BorrowDate = Convert.ToDateTime(reader["BorrowDate"]),
        DueDate = Convert.ToDateTime(reader["DueDate"]),
        Status = Convert.ToString(reader["Status"]) ?? string.Empty
    };
}
