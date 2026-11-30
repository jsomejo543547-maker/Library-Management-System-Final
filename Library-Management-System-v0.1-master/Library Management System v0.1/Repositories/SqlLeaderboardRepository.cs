using Microsoft.Data.SqlClient;

namespace Library_Management_System_v0._1.Repositories;

public sealed class SqlLeaderboardRepository : ILeaderboardRepository
{
    public Task<IReadOnlyList<LeaderboardEntry>> GetMostLikedAsync(CancellationToken cancellationToken) =>
        QueryAsync(@"SELECT TOP 5 ROW_NUMBER() OVER (ORDER BY Likes DESC, Title ASC, BookID ASC) AS Rank, BookID, Author, Title, Likes AS Value
FROM Books WHERE IsActive=1 ORDER BY Likes DESC, Title ASC, BookID ASC", cancellationToken);

    public Task<IReadOnlyList<LeaderboardEntry>> GetMostBorrowedAsync(CancellationToken cancellationToken) =>
        QueryAsync(@"SELECT TOP 5 ROW_NUMBER() OVER (ORDER BY COUNT(br.BorrowID) DESC, b.Title ASC, b.BookID ASC) AS Rank,
b.BookID, b.Author, b.Title, COUNT(br.BorrowID) AS Value
FROM Books b LEFT JOIN BorrowRecords br ON b.BookID=br.BookID
WHERE b.IsActive=1 GROUP BY b.BookID, b.Author, b.Title ORDER BY Value DESC, b.Title ASC, b.BookID ASC", cancellationToken);

    public Task<IReadOnlyList<LeaderboardEntry>> GetMostViewedAsync(CancellationToken cancellationToken) =>
        QueryAsync(@"SELECT TOP 5 ROW_NUMBER() OVER (ORDER BY Views DESC, Title ASC, BookID ASC) AS Rank, BookID, Author, Title, Views AS Value
FROM Books WHERE IsActive=1 ORDER BY Views DESC, Title ASC, BookID ASC", cancellationToken);

    private static async Task<IReadOnlyList<LeaderboardEntry>> QueryAsync(string sql, CancellationToken cancellationToken)
    {
        var entries = new List<LeaderboardEntry>();
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            entries.Add(new LeaderboardEntry(Convert.ToInt32(reader["Rank"]),
                Convert.ToString(reader["Title"]) ?? string.Empty, Convert.ToInt32(reader["Value"]))
            {
                BookID = Convert.ToString(reader["BookID"]) ?? string.Empty,
                Author = Convert.ToString(reader["Author"]) ?? string.Empty
            });
        return entries;
    }
}
