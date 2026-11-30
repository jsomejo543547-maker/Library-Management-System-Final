using Microsoft.Data.SqlClient;
using System.Data;

namespace Library_Management_System_v0._1.Data
{
    public class DatabaseConnection
    {
        public const string ConnectionEnvironmentVariable = "LMS_CONNECTION_STRING";
        private const string DefaultConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=LibraryDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            string? configured = Environment.GetEnvironmentVariable(ConnectionEnvironmentVariable);
            return new SqlConnection(string.IsNullOrWhiteSpace(configured) ? DefaultConnectionString : configured);
        }

        // Keep the existing SqlClient/DataTable architecture while reading rows asynchronously.
        internal static async Task FillAsync(SqlDataAdapter adapter, DataTable table, CancellationToken token)
        {
            using var reader = await adapter.SelectCommand!.ExecuteReaderAsync(token);
            for (int i = 0; i < reader.FieldCount; i++)
                table.Columns.Add(reader.GetName(i), reader.GetFieldType(i));
            int count = 0;
            while (await reader.ReadAsync(token))
            {
                var values = new object[reader.FieldCount];
                reader.GetValues(values);
                table.Rows.Add(values);
                if (++count % 128 == 0) await Task.Yield();
            }
            token.ThrowIfCancellationRequested();
        }
    }
}
