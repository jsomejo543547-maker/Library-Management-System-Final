using Microsoft.Data.SqlClient;

namespace Library_Management_System_v0._1.Repositories;

/// <summary>SQL implementation for student catalog reads and catalog actions.</summary>
public sealed class SqlStudentCatalogRepository : IStudentCatalogRepository
{
    public async Task<Book?> FindActiveBookByIdAsync(string bookId, CancellationToken cancellationToken)
    {
        const string sql = @"SELECT BookID, Title, Author, Category, Summary, Quantity, AvailableQuantity
FROM Books WHERE BookID=@BookID AND IsActive=1";
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@BookID", bookId);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken)) return null;
        return new Book
        {
            BookID = ReadString(reader, "BookID"),
            Title = ReadString(reader, "Title"),
            Author = ReadString(reader, "Author"),
            Category = ReadString(reader, "Category"),
            Summary = ReadString(reader, "Summary"),
            Quantity = ReadInt(reader, "Quantity"),
            AvailableQuantity = ReadInt(reader, "AvailableQuantity")
        };
    }

    public async Task RecordViewAsync(int studentId, string bookId, CancellationToken cancellationToken)
    {
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            if (!await LockCatalogActionAsync(connection, transaction, studentId, bookId, true, cancellationToken))
            { await transaction.RollbackAsync(CancellationToken.None); return; }
            await using var command = new SqlCommand(@"INSERT INTO BookViews(BookID,StudentID) VALUES(@BookID,@StudentID);
UPDATE Books SET Views=Views+1 WHERE BookID=@BookID AND IsActive=1;", connection, transaction);
            command.Parameters.AddWithValue("@BookID", bookId);
            command.Parameters.AddWithValue("@StudentID", studentId);
            await command.ExecuteNonQueryAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch { await TransactionCleanup.RollbackAsync(transaction); throw; }
    }

    public async Task<IReadOnlyList<string>> GetActiveCategoriesAsync(CancellationToken cancellationToken)
    {
        const string sql = @"
SELECT DISTINCT Category
FROM Books
WHERE IsActive = 1 AND Category IS NOT NULL AND Category <> ''
ORDER BY Category";

        var categories = new List<string>();
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            categories.Add(reader.GetString(0));
        return categories;
    }

    public async Task<IReadOnlyList<Book>> SearchActiveBooksAsync(
        int studentId, string searchTerm, string? category, CancellationToken cancellationToken)
    {
        const string sql = @"
SELECT BookID, Title, Author, Category, Summary, Quantity, AvailableQuantity, Likes, Views,
       CASE WHEN EXISTS (
           SELECT 1 FROM BookLikes bl WHERE bl.BookID = Books.BookID AND bl.StudentID = @StudentID
       ) THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS IsLiked
FROM Books
WHERE IsActive = 1
  AND (@Search = '' OR BookID LIKE @Pattern OR Title LIKE @Pattern OR Author LIKE @Pattern OR Category LIKE @Pattern)
  AND (@Category IS NULL OR Category = @Category)
ORDER BY Category, Title";

        var books = new List<Book>();
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Search", searchTerm);
        command.Parameters.AddWithValue("@Pattern", "%" + searchTerm + "%");
        command.Parameters.AddWithValue("@StudentID", studentId);
        command.Parameters.AddWithValue("@Category", (object?)category ?? DBNull.Value);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            books.Add(new Book
            {
                BookID = ReadString(reader, "BookID"),
                Title = ReadString(reader, "Title"),
                Author = ReadString(reader, "Author"),
                Category = ReadString(reader, "Category"),
                Summary = ReadString(reader, "Summary"),
                Quantity = ReadInt(reader, "Quantity"),
                AvailableQuantity = ReadInt(reader, "AvailableQuantity"),
                Likes = ReadInt(reader, "Likes"),
                Views = ReadInt(reader, "Views"),
                IsLiked = !reader.IsDBNull(reader.GetOrdinal("IsLiked")) && reader.GetBoolean(reader.GetOrdinal("IsLiked"))
            });
        }
        return books;
    }

    public async Task<BorrowOutcome> BorrowAsync(int studentId, string bookId, DateTime borrowedAt, DateTime dueAt, CancellationToken cancellationToken)
    {
        // Both entry points use the same guarded inventory transaction and lock order.
        var outcome = await new SqlBorrowingRepository().BorrowAsync(studentId, bookId, borrowedAt, dueAt, cancellationToken);
        return outcome switch
        {
            BorrowingOutcome.Success => BorrowOutcome.Success,
            BorrowingOutcome.StudentUnavailable => BorrowOutcome.StudentUnavailable,
            BorrowingOutcome.AlreadyBorrowed => BorrowOutcome.AlreadyBorrowed,
            _ => BorrowOutcome.BookUnavailable
        };
    }

    public Task<bool> TryLikeAsync(int studentId, string bookId, CancellationToken cancellationToken) =>
        SetLikeAsync(studentId, bookId, true, cancellationToken);

    public Task<bool> TryUnlikeAsync(int studentId, string bookId, CancellationToken cancellationToken) =>
        SetLikeAsync(studentId, bookId, false, cancellationToken);

    private static async Task<bool> SetLikeAsync(int studentId, string bookId, bool liked, CancellationToken token)
    {
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(token);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(token);
        try
        {
            if (!await LockCatalogActionAsync(connection, transaction, studentId, bookId, liked, token))
            { await transaction.RollbackAsync(CancellationToken.None); return false; }
            string sql = liked ? @"
IF EXISTS(SELECT 1 FROM BookLikes WITH(UPDLOCK,HOLDLOCK) WHERE BookID=@BookID AND StudentID=@StudentID)
    SELECT 0;
ELSE BEGIN
    INSERT INTO BookLikes(BookID,StudentID) VALUES(@BookID,@StudentID);
    UPDATE Books SET Likes=Likes+1 WHERE BookID=@BookID;
    SELECT 1;
END;" : @"
DELETE FROM BookLikes WHERE BookID=@BookID AND StudentID=@StudentID;
DECLARE @Removed int=@@ROWCOUNT;
IF @Removed>0 UPDATE Books SET Likes=CASE WHEN Likes>=@Removed THEN Likes-@Removed ELSE 0 END WHERE BookID=@BookID;
SELECT @Removed;";
            await using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.AddWithValue("@BookID", bookId);
            command.Parameters.AddWithValue("@StudentID", studentId);
            int changed = Convert.ToInt32(await command.ExecuteScalarAsync(token));
            await transaction.CommitAsync(token);
            return changed > 0;
        }
        catch { await TransactionCleanup.RollbackAsync(transaction); throw; }
    }

    private static async Task<bool> LockCatalogActionAsync(SqlConnection connection, SqlTransaction transaction, int studentId,
        string bookId, bool requireActiveBook, CancellationToken token)
    {
        // Use the same student -> book order as borrow/return to avoid crossed locks.
        await using var student = new SqlCommand("SELECT COUNT(*) FROM Users WITH(UPDLOCK,HOLDLOCK) WHERE UserID=@ID AND Role='Student' AND IsActive=1", connection, transaction);
        student.Parameters.AddWithValue("@ID", studentId);
        if (Convert.ToInt32(await student.ExecuteScalarAsync(token)) != 1) return false;
        await using var book = new SqlCommand("SELECT COUNT(*) FROM Books WITH(UPDLOCK,HOLDLOCK) WHERE BookID=@ID AND (@Active=0 OR IsActive=1)", connection, transaction);
        book.Parameters.AddWithValue("@ID", bookId);
        book.Parameters.AddWithValue("@Active", requireActiveBook);
        return Convert.ToInt32(await book.ExecuteScalarAsync(token)) == 1;
    }

    private static string ReadString(SqlDataReader reader, string name)
    {
        int ordinal = reader.GetOrdinal(name);
        return reader.IsDBNull(ordinal) ? string.Empty : Convert.ToString(reader.GetValue(ordinal)) ?? string.Empty;
    }

    private static int ReadInt(SqlDataReader reader, string name)
    {
        int ordinal = reader.GetOrdinal(name);
        return reader.IsDBNull(ordinal) ? 0 : Convert.ToInt32(reader.GetValue(ordinal));
    }
}

