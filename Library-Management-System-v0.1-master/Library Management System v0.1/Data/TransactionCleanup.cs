using Microsoft.Data.SqlClient;

namespace Library_Management_System_v0._1.Data;

internal static class TransactionCleanup
{
    internal static async Task RollbackAsync(SqlTransaction transaction)
    {
        if (transaction.Connection is null) return;
        try { await transaction.RollbackAsync(CancellationToken.None); }
        catch (Exception error) { ApplicationDiagnostics.Record("Rollback after database failure", error); }
    }
}
