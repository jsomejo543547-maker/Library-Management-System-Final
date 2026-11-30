using System.Diagnostics;
using Microsoft.Data.SqlClient;

namespace Library_Management_System_v0._1.Helpers;

// Record only fixed operation/stage names, timings and error codes. Never exception
// messages, SQL text, parameter values, names, passwords or hashes.
internal sealed class AccountOperationDiagnostics(string operation) : IDisposable
{
    private readonly Stopwatch timer = Stopwatch.StartNew();
    private string stage = "Starting";
    private long lastMark;
    private bool finished;

    internal void Mark(string next)
    {
        Write($"{stage}: {timer.ElapsedMilliseconds - lastMark} ms");
        stage = next;
        lastMark = timer.ElapsedMilliseconds;
    }

    internal void Complete()
    {
        if (finished) return;
        Write($"{stage}: {timer.ElapsedMilliseconds - lastMark} ms; completed; total {timer.ElapsedMilliseconds} ms");
        finished = true;
    }

    internal string FailureMessage(Exception error)
    {
        string code = error is SqlException sql ? $"SQL {sql.Number}" : $"{error.GetType().Name} / 0x{error.HResult:X8}";
        Write($"{stage}: {timer.ElapsedMilliseconds - lastMark} ms; failed {code}; total {timer.ElapsedMilliseconds} ms; debugger={Debugger.IsAttached}");
        finished = true;
        string reason = error is SqlException db && db.Number == -2
            ? "The database request timed out."
            : error is SqlException duplicate && (duplicate.Number == 2601 || duplicate.Number == 2627)
                ? "That username already exists."
                : "The operation could not be completed.";
        return $"{reason}\nStep: {stage}\nError code: {code}\nPlease retry. If it fails again, share this error code and step.";
    }

    private void Write(string detail)
    {
        try
        {
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LibraryManagementSystem");
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, "account-diagnostics.log");
            // Keep only a small bounded log. All content is credential-free metadata.
            if (File.Exists(path) && new FileInfo(path).Length > 256_000) File.WriteAllText(path, "");
            File.AppendAllText(path, $"{DateTimeOffset.Now:O} {operation}: {detail}{Environment.NewLine}");
        }
        catch { /* Diagnostic I/O must never prevent account access. */ }
    }

    public void Dispose()
    {
        if (!finished) Write($"{stage}: stopped; total {timer.ElapsedMilliseconds} ms");
    }
}
