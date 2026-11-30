using Microsoft.Data.SqlClient;

namespace Library_Management_System_v0._1.Repositories;

public sealed class SqlLibrarianDashboardRepository : ILibrarianDashboardRepository
{
    public async Task<LibrarianDashboardSnapshot> GetSnapshotAsync(CancellationToken cancellationToken)
    {
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);

        long[] stats = new long[7];
        await using (var command = new SqlCommand(@"SELECT
(SELECT COALESCE(SUM(CAST(Quantity AS bigint)),0) FROM Books WHERE IsActive=1),
(SELECT COALESCE(SUM(CAST(AvailableQuantity AS bigint)),0) FROM Books WHERE IsActive=1),
(SELECT COUNT_BIG(*) FROM BorrowRecords WHERE ReturnDate IS NULL AND Status IN ('Borrowed','Overdue')),
(SELECT COUNT_BIG(*) FROM Users WHERE IsActive=1),
(SELECT COUNT_BIG(*) FROM BorrowRecords WHERE ReturnDate IS NULL AND Status IN ('Borrowed','Overdue') AND DueDate<CONVERT(date,GETDATE())),
(SELECT COUNT_BIG(*) FROM BorrowRecords WHERE ReturnDate IS NULL AND Status IN ('Borrowed','Overdue') AND DueDate>=CONVERT(date,GETDATE()) AND DueDate<DATEADD(day,8,CONVERT(date,GETDATE()))),
(SELECT COUNT_BIG(*) FROM Books WHERE IsActive=1 AND AvailableQuantity<=1)", connection))
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            if (await reader.ReadAsync(cancellationToken))
                for (int i = 0; i < stats.Length; i++) stats[i] = reader.GetInt64(i);
        }

        var recent = new List<DashboardTransaction>();
        await using (var command = new SqlCommand(@"SELECT TOP (20) br.BorrowID, e.EventTime, e.Action,
COALESCE(b.Title, br.BookID) AS Title, COALESCE(u.FullName, CONVERT(nvarchar(20),br.StudentID)) AS Borrower
FROM BorrowRecords br
LEFT JOIN Books b ON b.BookID=br.BookID
LEFT JOIN Users u ON u.UserID=br.StudentID
CROSS APPLY (VALUES (br.BorrowDate, N'Borrowed'), (br.ReturnDate, N'Returned')) e(EventTime,Action)
WHERE e.EventTime IS NOT NULL
ORDER BY e.EventTime DESC, br.BorrowID DESC, e.Action DESC", connection))
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
            while (await reader.ReadAsync(cancellationToken))
                recent.Add(new DashboardTransaction(Convert.ToInt32(reader["BorrowID"]), Convert.ToDateTime(reader["EventTime"]),
                    Convert.ToString(reader["Action"]) ?? string.Empty, Convert.ToString(reader["Title"]) ?? string.Empty,
                    Convert.ToString(reader["Borrower"]) ?? string.Empty));

        return new LibrarianDashboardSnapshot
        {
            TotalBookCopies = stats[0], AvailableCopies = stats[1], OutstandingLoans = stats[2],
            ActiveAccounts = stats[3], OverdueLoans = stats[4], RecentTransactions = recent,
            DueInNextSevenDays = stats[5], LowStockTitles = stats[6],
            MostLiked = await ReadMetricsAsync(connection, @"SELECT TOP 5 BookID, Title, Likes AS Value FROM Books WHERE IsActive=1 ORDER BY Likes DESC,Title ASC,BookID ASC", cancellationToken),
            MostBorrowed = await ReadMetricsAsync(connection, @"SELECT TOP 5 b.BookID, b.Title, COUNT(br.BorrowID) AS Value FROM Books b LEFT JOIN BorrowRecords br ON b.BookID=br.BookID WHERE b.IsActive=1 GROUP BY b.BookID, b.Title ORDER BY Value DESC,b.Title ASC,b.BookID ASC", cancellationToken),
            MostViewed = await ReadMetricsAsync(connection, @"SELECT TOP 5 BookID, Title, Views AS Value FROM Books WHERE IsActive=1 ORDER BY Views DESC,Title ASC,BookID ASC", cancellationToken)
        };
    }

    private static async Task<IReadOnlyList<DashboardBookMetric>> ReadMetricsAsync(SqlConnection connection, string sql, CancellationToken cancellationToken)
    {
        var rows = new List<DashboardBookMetric>();
        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            rows.Add(new DashboardBookMetric(Convert.ToString(reader["BookID"]) ?? string.Empty,
                Convert.ToString(reader["Title"]) ?? string.Empty, Convert.ToInt32(reader["Value"])));
        return rows;
    }
}
