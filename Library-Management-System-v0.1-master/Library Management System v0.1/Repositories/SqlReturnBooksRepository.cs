using Microsoft.Data.SqlClient;

namespace Library_Management_System_v0._1.Repositories;

public sealed class SqlReturnBooksRepository : IReturnBooksRepository
{
    public async Task<int> UpdateOverdueStatusesAsync(CancellationToken cancellationToken)
    {
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand("UPDATE BorrowRecords SET Status='Overdue' WHERE Status='Borrowed' AND ReturnDate IS NULL AND DueDate<CONVERT(date,GETDATE())", connection);
        return await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ActiveLoan>> FindActiveLoansAsync(CancellationToken cancellationToken)
    {
        const string sql = @"SELECT br.BorrowID, br.BookID, b.Title, u.UserID AS StudentID, u.FullName AS StudentName,
br.BorrowDate, br.DueDate, br.ReturnDate, br.Status
FROM BorrowRecords br
INNER JOIN Books b ON br.BookID=b.BookID
INNER JOIN Users u ON br.StudentID=u.UserID
WHERE br.ReturnDate IS NULL AND br.Status IN ('Borrowed','Overdue') ORDER BY br.DueDate ASC";
        var rows = new List<ActiveLoan>();
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            rows.Add(new ActiveLoan
            {
                BorrowID = Convert.ToInt32(reader["BorrowID"]),
                BookID = Convert.ToString(reader["BookID"]) ?? string.Empty,
                Title = Convert.ToString(reader["Title"]) ?? string.Empty,
                StudentID = Convert.ToInt32(reader["StudentID"]),
                StudentName = Convert.ToString(reader["StudentName"]) ?? string.Empty,
                BorrowDate = Convert.ToDateTime(reader["BorrowDate"]),
                DueDate = Convert.ToDateTime(reader["DueDate"]),
                ReturnDate = reader["ReturnDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["ReturnDate"]),
                Status = Convert.ToString(reader["Status"]) ?? string.Empty
            });
        }
        return rows;
    }

    public async Task<bool> UpdateDueDateAsync(int borrowId, DateTime dueDate, CancellationToken cancellationToken)
    {
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(@"UPDATE BorrowRecords SET DueDate=@DueDate, Status='Borrowed'
WHERE BorrowID=@BorrowID AND ReturnDate IS NULL AND Status IN ('Borrowed','Overdue') AND @DueDate>=CONVERT(date,BorrowDate)", connection);
        command.Parameters.AddWithValue("@DueDate", dueDate);
        command.Parameters.AddWithValue("@BorrowID", borrowId);
        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    public async Task ReturnAsync(int borrowId, string bookId, CancellationToken cancellationToken)
    {
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        string actualBookId;
        int studentId;
        await using (var identity = new SqlCommand(@"SELECT BookID,StudentID FROM BorrowRecords
WHERE BorrowID=@ID AND BookID=@BookID AND ReturnDate IS NULL AND Status IN('Borrowed','Overdue')", connection))
        {
            identity.Parameters.AddWithValue("@ID", borrowId);
            identity.Parameters.AddWithValue("@BookID", bookId);
            await using var reader = await identity.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
                throw new BusinessRuleException("The selected active borrowing record no longer matches this book. Reload the list.");
            actualBookId = reader.GetString(0);
            studentId = reader.GetInt32(1);
        }
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            // Match borrowing's student -> book -> loan lock order. Read the BookID
            // from the database; the UI's BookID is only a consistency check.
            await using (var student = new SqlCommand("SELECT UserID FROM Users WITH(UPDLOCK,HOLDLOCK) WHERE UserID=@ID", connection, transaction))
            {
                student.Parameters.AddWithValue("@ID", studentId);
                if (await student.ExecuteScalarAsync(cancellationToken) is null)
                    throw new BusinessRuleException("The borrowing record's student no longer exists.");
            }
            int availableCopies, totalCopies;
            await using (var book = new SqlCommand("SELECT AvailableQuantity,Quantity FROM Books WITH(UPDLOCK,HOLDLOCK) WHERE BookID=@ID", connection, transaction))
            {
                book.Parameters.AddWithValue("@ID", actualBookId);
                await using var reader = await book.ExecuteReaderAsync(cancellationToken);
                if (!await reader.ReadAsync(cancellationToken))
                    throw new BusinessRuleException("The borrowing record's book no longer exists.");
                availableCopies = reader.GetInt32(0);
                totalCopies = reader.GetInt32(1);
            }
            await using (var update = new SqlCommand(@"UPDATE BorrowRecords SET ReturnDate=GETDATE(),Status='Returned'
WHERE BorrowID=@ID AND BookID=@BookID AND StudentID=@StudentID AND ReturnDate IS NULL AND Status IN('Borrowed','Overdue')", connection, transaction))
            {
                update.Parameters.AddWithValue("@ID", borrowId);
                update.Parameters.AddWithValue("@BookID", actualBookId);
                update.Parameters.AddWithValue("@StudentID", studentId);
                if (await update.ExecuteNonQueryAsync(cancellationToken) != 1)
                    throw new BusinessRuleException("This borrowing record has already been returned or changed. Reload the list.");
            }
            if (availableCopies >= totalCopies)
                throw new BusinessRuleException("The book inventory needs review before this return can be recorded. No changes were saved.");
            await using (var increment = new SqlCommand("UPDATE Books SET AvailableQuantity=AvailableQuantity+1 WHERE BookID=@ID AND AvailableQuantity<Quantity", connection, transaction))
            {
                increment.Parameters.AddWithValue("@ID", actualBookId);
                if (await increment.ExecuteNonQueryAsync(cancellationToken) != 1)
                    throw new BusinessRuleException("The inventory changed before the return completed. No changes were saved.");
            }
            await transaction.CommitAsync(cancellationToken);
        }
        catch { await TransactionCleanup.RollbackAsync(transaction); throw; }
    }
}
