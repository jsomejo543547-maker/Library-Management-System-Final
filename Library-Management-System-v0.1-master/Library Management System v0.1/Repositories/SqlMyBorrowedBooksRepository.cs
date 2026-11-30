using Microsoft.Data.SqlClient;

namespace Library_Management_System_v0._1.Repositories;

public sealed class SqlMyBorrowedBooksRepository : IMyBorrowedBooksRepository
{
    public async Task<IReadOnlyList<BorrowedBook>> FindActiveByStudentAsync(int studentId, CancellationToken cancellationToken)
    {
        const string sql = @"
SELECT br.BorrowID, b.BookID, b.Title, b.Author, br.BorrowDate, br.DueDate, br.Status
FROM BorrowRecords br
INNER JOIN Books b ON br.BookID=b.BookID
WHERE br.StudentID=@StudentID AND br.ReturnDate IS NULL AND br.Status IN ('Borrowed','Overdue')
ORDER BY br.DueDate ASC";
        var records = new List<BorrowedBook>();
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@StudentID", studentId);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            records.Add(new BorrowedBook
            {
                BorrowID = Convert.ToInt32(reader["BorrowID"]),
                BookID = Convert.ToString(reader["BookID"]) ?? string.Empty,
                Title = Convert.ToString(reader["Title"]) ?? string.Empty,
                Author = Convert.ToString(reader["Author"]) ?? string.Empty,
                BorrowDate = Convert.ToDateTime(reader["BorrowDate"]),
                DueDate = Convert.ToDateTime(reader["DueDate"]),
                Status = Convert.ToString(reader["Status"]) ?? string.Empty
            });
        }
        return records;
    }
}
