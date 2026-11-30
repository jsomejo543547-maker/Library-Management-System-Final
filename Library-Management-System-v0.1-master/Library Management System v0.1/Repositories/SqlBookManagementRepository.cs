using Microsoft.Data.SqlClient;

namespace Library_Management_System_v0._1.Repositories;

public sealed class SqlBookManagementRepository : IBookManagementRepository
{
    public async Task<BookInventoryTotals> GetInventoryTotalsAsync(CancellationToken cancellationToken)
    {
        const string sql = @"SELECT
(SELECT COUNT_BIG(*) FROM Books WHERE IsActive=1) AS ActiveTitles,
(SELECT COALESCE(SUM(CAST(Quantity AS bigint)),0) FROM Books WHERE IsActive=1) AS TotalCopies,
(SELECT COUNT_BIG(*) FROM BorrowRecords WHERE ReturnDate IS NULL AND Status IN ('Borrowed','Overdue')) AS CopiesOnLoan,
(SELECT COUNT_BIG(*) FROM Books WHERE IsActive=0) AS ArchivedBooks";
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        await reader.ReadAsync(cancellationToken);
        return new BookInventoryTotals(reader.GetInt64(0), reader.GetInt64(1), reader.GetInt64(2), reader.GetInt64(3));
    }

    public Task<IReadOnlyList<Book>> FindActiveAsync(string search, CancellationToken cancellationToken) =>
        FindAsync(@"SELECT BookID, Title, Author, Category, Summary, Quantity, AvailableQuantity, ArchivedAt,
CASE WHEN IsActive=0 THEN 'Archived' WHEN AvailableQuantity=0 THEN 'Borrowed' ELSE 'Available' END AS Status
FROM Books WHERE IsActive=1 AND (@Search='' OR BookID LIKE @Pattern OR Title LIKE @Pattern OR Author LIKE @Pattern OR Category LIKE @Pattern)
ORDER BY Title", search, cancellationToken);

    public Task<IReadOnlyList<Book>> FindArchivedAsync(CancellationToken cancellationToken) =>
        FindAsync(@"SELECT BookID, Title, Author, Category, Summary, Quantity, AvailableQuantity, ArchivedAt, 'Removed' AS Status
FROM Books WHERE IsActive=0 ORDER BY Title", null, cancellationToken);

    private static async Task<IReadOnlyList<Book>> FindAsync(string sql, string? search, CancellationToken cancellationToken)
    {
        var books = new List<Book>();
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        if (search is not null)
        {
            command.Parameters.AddWithValue("@Search", search);
            command.Parameters.AddWithValue("@Pattern", "%" + search + "%");
        }
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            books.Add(new Book
            {
                BookID = Convert.ToString(reader["BookID"]) ?? string.Empty,
                Title = Convert.ToString(reader["Title"]) ?? string.Empty,
                Author = Convert.ToString(reader["Author"]) ?? string.Empty,
                Category = Convert.ToString(reader["Category"]) ?? string.Empty,
                Summary = reader["Summary"] == DBNull.Value ? string.Empty : Convert.ToString(reader["Summary"]) ?? string.Empty,
                Quantity = Convert.ToInt32(reader["Quantity"]),
                AvailableQuantity = Convert.ToInt32(reader["AvailableQuantity"]),
                ArchivedAt = reader["ArchivedAt"] == DBNull.Value ? null : Convert.ToDateTime(reader["ArchivedAt"]),
                Status = Convert.ToString(reader["Status"]) ?? string.Empty
            });
        return books;
    }

    public async Task<string?> FindLatestGeneratedIdAsync(CancellationToken cancellationToken)
    {
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand("SELECT TOP 1 BookID FROM Books WHERE LEFT(BookID,3)='MFI' AND TRY_CONVERT(int,SUBSTRING(BookID,4,47)) IS NOT NULL ORDER BY TRY_CONVERT(int,SUBSTRING(BookID,4,47)) DESC,BookID DESC", connection);
        object? value = await command.ExecuteScalarAsync(cancellationToken);
        return value is null or DBNull ? null : Convert.ToString(value);
    }

    public async Task AddAsync(Book book, CancellationToken cancellationToken)
    {
        const string sql = @"INSERT INTO Books (BookID, Title, Author, Category, Summary, Quantity, AvailableQuantity, Likes, Views)
VALUES (@BookID, @Title, @Author, @Category, @Summary, @Quantity, @AvailableQuantity, 0, 0)";
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        AddBookParameters(command, book);
        command.Parameters.AddWithValue("@AvailableQuantity", book.Quantity);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<(BookUpdateOutcome Outcome, int BorrowedCopies)> UpdateInventoryAsync(Book book, CancellationToken cancellationToken)
    {
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            // Borrowing and returning take this same book lock before changing active loans.
            await using var current = new SqlCommand("SELECT BookID FROM Books WITH(UPDLOCK,HOLDLOCK) WHERE BookID=@ID AND IsActive=1", connection, transaction);
            current.Parameters.AddWithValue("@ID", book.BookID);
            if (await current.ExecuteScalarAsync(cancellationToken) is null)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                return (BookUpdateOutcome.NotFound, 0);
            }
            await using var loans = new SqlCommand("SELECT COUNT(*) FROM BorrowRecords WHERE BookID=@ID AND ReturnDate IS NULL AND Status IN('Borrowed','Overdue')", connection, transaction);
            loans.Parameters.AddWithValue("@ID", book.BookID);
            int borrowed = Convert.ToInt32(await loans.ExecuteScalarAsync(cancellationToken));
            if (book.Quantity < borrowed)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                return (BookUpdateOutcome.QuantityBelowBorrowedCopies, borrowed);
            }
            await using var command = new SqlCommand(@"UPDATE Books SET Title=@Title,Author=@Author,Category=@Category,Summary=@Summary,
Quantity=@Quantity,AvailableQuantity=@AvailableQuantity WHERE BookID=@BookID AND IsActive=1", connection, transaction);
            AddBookParameters(command, book);
            command.Parameters.AddWithValue("@AvailableQuantity", book.Quantity - borrowed);
            if (await command.ExecuteNonQueryAsync(cancellationToken) != 1)
                throw new BusinessRuleException("The book changed before the update completed. Reload the list.");
            await transaction.CommitAsync(cancellationToken);
            return (BookUpdateOutcome.Updated, borrowed);
        }
        catch { await TransactionCleanup.RollbackAsync(transaction); throw; }
    }

    private static void AddBookParameters(SqlCommand command, Book book)
    {
        command.Parameters.AddWithValue("@BookID", book.BookID);
        command.Parameters.AddWithValue("@Title", book.Title);
        command.Parameters.AddWithValue("@Author", book.Author);
        command.Parameters.AddWithValue("@Category", book.Category);
        command.Parameters.AddWithValue("@Summary", book.Summary);
        command.Parameters.AddWithValue("@Quantity", book.Quantity);
    }
}
