using System.Data;

using Microsoft.Data.SqlClient;

namespace Library_Management_System_v0._1.Repositories;

/// <summary>SQL transaction for guarded archive and restore operations.</summary>
public sealed class SqlArchiveRepository : IArchiveRepository
{
    public async Task SetActiveAsync(int actorId, ArchiveEntity entity, object id, bool active, CancellationToken cancellationToken)
    {
        bool student = entity == ArchiveEntity.Student;
        string table = student ? "Users" : "Books";
        string key = student ? "UserID" : "BookID";

        await using var connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            await using (var authorization = new SqlCommand(@"
SELECT COUNT(*) FROM Users WITH (HOLDLOCK)
WHERE UserID=@Actor AND Role IN ('Librarian','Admin') AND IsActive=1", connection, transaction))
            {
                authorization.Parameters.AddWithValue("@Actor", actorId);
                if (Convert.ToInt32(await authorization.ExecuteScalarAsync(cancellationToken)) != 1)
                    throw new ArchiveOperationException("Only an active administrator or librarian can archive or restore records. Sign in again.");
            }

            await using (var target = new SqlCommand(
                $"SELECT IsActive FROM {table} WITH (UPDLOCK,HOLDLOCK) WHERE {key}=@ID" + (student ? " AND Role='Student'" : ""),
                connection, transaction))
            {
                target.Parameters.AddWithValue("@ID", id);
                object? state = await target.ExecuteScalarAsync(cancellationToken);
                if (state is null or DBNull)
                    throw new ArchiveOperationException("The selected record no longer exists. Refresh the list.");
                if (Convert.ToBoolean(state) == active)
                    throw new ArchiveOperationException("The record has already changed. Refresh the list before continuing.");
            }

            if (!active)
            {
                await using var loans = new SqlCommand(
                    $"SELECT COUNT(*) FROM BorrowRecords WITH (UPDLOCK,HOLDLOCK) WHERE {(student ? "StudentID" : "BookID")}=@ID AND ReturnDate IS NULL AND Status IN ('Borrowed','Overdue')",
                    connection, transaction);
                loans.Parameters.AddWithValue("@ID", id);
                if (Convert.ToInt32(await loans.ExecuteScalarAsync(cancellationToken)) > 0)
                    throw new ArchiveOperationException("Return all outstanding loans before archiving this record.");
            }

            await using (var update = new SqlCommand(
                $"UPDATE {table} SET IsActive=@Active, ArchivedAt=CASE WHEN @Active=1 THEN NULL ELSE SYSUTCDATETIME() END WHERE {key}=@ID",
                connection, transaction))
            {
                update.Parameters.AddWithValue("@Active", active);
                update.Parameters.AddWithValue("@ID", id);
                await update.ExecuteNonQueryAsync(cancellationToken);
            }
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await TransactionCleanup.RollbackAsync(transaction);
            throw;
        }
    }
}
