using Microsoft.Data.SqlClient;
using Library_Management_System_v0._1.ViewModels;
namespace Library_Management_System_v0._1.Repositories;

/// <summary>Uses existing BookLikes only. LikeID is insertion order; no like timestamps are stored.</summary>
public sealed class SqlStudentHomeLikesRepository : IStudentHomeLikesRepository
{
    public async Task<StudentHomeLikes> ReadAsync(int studentId, CancellationToken token)
    {
        const string sql = @"SELECT COUNT_BIG(DISTINCT bl.BookID) FROM BookLikes bl
JOIN Books b ON b.BookID=bl.BookID WHERE bl.StudentID=@StudentID AND b.IsActive=1;
SELECT TOP(2) b.BookID,b.Title,b.Author,MAX(bl.LikeID) AS LatestLikeID
FROM BookLikes bl JOIN Books b ON b.BookID=bl.BookID
WHERE bl.StudentID=@StudentID AND b.IsActive=1
GROUP BY b.BookID,b.Title,b.Author ORDER BY MAX(bl.LikeID) DESC,b.BookID;";
        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(token);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@StudentID", studentId);
        await using var reader = await command.ExecuteReaderAsync(token);
        await reader.ReadAsync(token);
        long count = reader.GetInt64(0);
        var recent = new List<BookCatalogItemViewModel>();
        await reader.NextResultAsync(token);
        while (await reader.ReadAsync(token)) recent.Add(new BookCatalogItemViewModel
        {
            BookID = Convert.ToString(reader["BookID"]) ?? "", Title = Convert.ToString(reader["Title"]) ?? "",
            Author = Convert.ToString(reader["Author"]) ?? "", IsLiked = true
        });
        return new StudentHomeLikes(count, recent);
    }
}
