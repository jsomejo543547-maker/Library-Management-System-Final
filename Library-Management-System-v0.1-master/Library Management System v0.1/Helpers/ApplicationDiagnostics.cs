using Microsoft.Data.SqlClient;

namespace Library_Management_System_v0._1.Helpers;

/// <summary>Bounded diagnostics containing operation names, exception types and numeric codes only.</summary>
internal static class ApplicationDiagnostics
{
    private static readonly object fileLock = new();

    internal static string FailureMessage(Exception error, string operation)
    {
        string reference = Record(operation, error);
        for (Exception? current = error; current is not null; current = current.InnerException)
        {
            if (current is BusinessRuleException or ArchiveOperationException or UnauthorizedAccessException ||
                current is ArgumentException && current.TargetSite?.DeclaringType?.Assembly == typeof(ApplicationDiagnostics).Assembly && current.TargetSite?.DeclaringType?.Namespace?.StartsWith("Library_Management_System_v0._1", StringComparison.Ordinal) == true)
                return current.Message;
            if (current is SqlException sql)
                return (sql.Number switch
                {
                    -2 => "The database request timed out. Try again.",
                    2601 or 2627 => "A record with this identifier already exists. Reload the list and try again.",
                    1205 => "Another operation used the same record. Try again.",
                    _ => "The database operation could not be completed. Check the connection or contact your administrator."
                }) + "\nReference: " + reference;
        }
        return "The operation could not be completed. Try again or contact your administrator.\nReference: " + reference;
    }

    internal static string Record(string operation, Exception? error = null)
    {
        string reference = Guid.NewGuid().ToString("N")[..8];
        var codes = new List<string>();
        for (Exception? current = error; current is not null && codes.Count < 8; current = current.InnerException)
            codes.Add(current is SqlException sql ? $"SqlException:{sql.Number}:{sql.State}" : $"{current.GetType().Name}:0x{current.HResult:X8}");
        try
        {
            lock (fileLock)
            {
                string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LibraryManagementSystem");
                Directory.CreateDirectory(folder);
                string path = Path.Combine(folder, "application-diagnostics.log");
                if (File.Exists(path) && new FileInfo(path).Length > 512_000) File.Move(path, path + ".previous", overwrite: true);
                File.AppendAllText(path, $"{DateTimeOffset.Now:O} {reference} {operation} {string.Join(" -> ", codes)}{Environment.NewLine}");
            }
        }
        catch { /* Failure to write diagnostics cannot prevent recovery. */ }
        return reference;
    }
}
