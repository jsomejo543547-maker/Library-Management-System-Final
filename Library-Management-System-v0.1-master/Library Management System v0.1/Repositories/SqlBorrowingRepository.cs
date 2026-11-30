using Microsoft.Data.SqlClient;

namespace Library_Management_System_v0._1.Repositories;

public sealed class SqlBorrowingRepository : IBorrowingRepository
{
    public async Task<IReadOnlyList<StudentAccount>> FindActiveStudentsAsync(CancellationToken cancellationToken)
    {
        var rows = new List<StudentAccount>();
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand("SELECT u.UserID, u.FullName, (SELECT COUNT(*) FROM BorrowRecords r WHERE r.StudentID=u.UserID AND r.ReturnDate IS NULL AND r.Status IN ('Borrowed','Overdue')) AS CurrentLoans FROM Users u WHERE u.Role='Student' AND u.IsActive=1 ORDER BY u.FullName", connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken)) rows.Add(new StudentAccount { UserID = Convert.ToInt32(reader["UserID"]), FullName = Convert.ToString(reader["FullName"]) ?? string.Empty, Borrowed = Convert.ToInt32(reader["CurrentLoans"]) });
        return rows;
    }

    public async Task<IReadOnlyList<Book>> FindAvailableBooksAsync(CancellationToken cancellationToken)
    {
        var rows = new List<Book>();
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand("SELECT BookID, Title, Author, Category, Quantity, AvailableQuantity FROM Books WHERE AvailableQuantity>0 AND IsActive=1 ORDER BY Title", connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken)) rows.Add(new Book { BookID = Convert.ToString(reader["BookID"]) ?? string.Empty, Title = Convert.ToString(reader["Title"]) ?? string.Empty, Author = Convert.ToString(reader["Author"]) ?? string.Empty, Category = Convert.ToString(reader["Category"]) ?? string.Empty, Quantity = Convert.ToInt32(reader["Quantity"]), AvailableQuantity = Convert.ToInt32(reader["AvailableQuantity"]) });
        return rows;
    }

    public async Task<BorrowingOutcome> BorrowAsync(int studentId, string bookId, DateTime borrowDate, DateTime dueDate, CancellationToken cancellationToken)
    {
        if (dueDate.Date < borrowDate.Date) throw new BusinessRuleException("The due date cannot be before the borrowing date.");
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            await using (var active = new SqlCommand("SELECT COUNT(*) FROM Users WITH (UPDLOCK,HOLDLOCK) WHERE UserID=@ID AND Role='Student' AND IsActive=1", connection, transaction))
            {
                active.Parameters.AddWithValue("@ID", studentId);
                if (Convert.ToInt32(await active.ExecuteScalarAsync(cancellationToken)) != 1) { await transaction.RollbackAsync(CancellationToken.None); return BorrowingOutcome.StudentUnavailable; }
            }
            await using (var existing = new SqlCommand("SELECT COUNT(*) FROM BorrowRecords WHERE StudentID=@StudentID AND BookID=@BookID AND ReturnDate IS NULL AND Status IN ('Borrowed','Overdue')", connection, transaction))
            {
                existing.Parameters.AddWithValue("@StudentID", studentId);
                existing.Parameters.AddWithValue("@BookID", bookId);
                if (Convert.ToInt32(await existing.ExecuteScalarAsync(cancellationToken)) > 0) { await transaction.RollbackAsync(CancellationToken.None); return BorrowingOutcome.AlreadyBorrowed; }
            }
            await using (var available = new SqlCommand("SELECT AvailableQuantity FROM Books WITH (UPDLOCK,HOLDLOCK) WHERE BookID=@BookID AND IsActive=1", connection, transaction))
            {
                available.Parameters.AddWithValue("@BookID", bookId);
                object? quantity = await available.ExecuteScalarAsync(cancellationToken);
                if (quantity is null or DBNull) { await transaction.RollbackAsync(CancellationToken.None); return BorrowingOutcome.BookNotFound; }
                if (Convert.ToInt32(quantity) <= 0) { await transaction.RollbackAsync(CancellationToken.None); return BorrowingOutcome.BookUnavailable; }
            }
            await using (var insert = new SqlCommand("INSERT INTO BorrowRecords (BookID, StudentID, BorrowDate, DueDate, ReturnDate, Status) VALUES (@BookID, @StudentID, @BorrowDate, @DueDate, NULL, 'Borrowed')", connection, transaction))
            {
                insert.Parameters.AddWithValue("@BookID", bookId);
                insert.Parameters.AddWithValue("@StudentID", studentId);
                insert.Parameters.AddWithValue("@BorrowDate", borrowDate);
                insert.Parameters.AddWithValue("@DueDate", dueDate);
                await insert.ExecuteNonQueryAsync(cancellationToken);
            }
            await using (var decrement = new SqlCommand("UPDATE Books SET AvailableQuantity=AvailableQuantity-1 WHERE BookID=@BookID AND IsActive=1 AND AvailableQuantity>0", connection, transaction))
            {
                decrement.Parameters.AddWithValue("@BookID", bookId);
                if (await decrement.ExecuteNonQueryAsync(cancellationToken) != 1)
                { await transaction.RollbackAsync(CancellationToken.None); return BorrowingOutcome.BookUnavailable; }
            }
            await transaction.CommitAsync(cancellationToken);
            return BorrowingOutcome.Success;
        }
        catch
        {
            await TransactionCleanup.RollbackAsync(transaction);
            throw;
        }
    }
}
