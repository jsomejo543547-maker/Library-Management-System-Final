using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;

namespace Library_Management_System_v0._1.Helpers;

[Flags]
internal enum LibraryData
{
    None = 0,
    Books = 1,
    Students = 2,
    Loans = 4,
    Activity = 8
}

// Notifications describe committed changes in this application, not a polling timer.
internal static class LibraryChanges
{
    internal static event Action<LibraryData, Form?>? Changed;
    internal static void Publish(LibraryData data, Form? source = null)
    {
        if (Changed is not { } subscribers) return;
        foreach (Action<LibraryData, Form?> subscriber in subscribers.GetInvocationList())
            try { subscriber(data, source); }
            catch (Exception error) { ApplicationDiagnostics.Record("Committed-change notification", error); }
    }
}

internal sealed class FormDataRefresh : IDisposable
{
    // A hosted form keeps its existing loader and presenter. The shell uses this
    // association because embedded forms do not receive top-level Activated events.
    private static readonly ConditionalWeakTable<Form, FormDataRefresh> owners = new();
    internal static FormDataRefresh? For(Form owner) => owners.TryGetValue(owner, out var updates) ? updates : null;
    private readonly Form form;
    private readonly LibraryData interests;
    private readonly Func<Task> reload;
    private readonly Action<LibraryData>? invalidate;
    private readonly bool disableContent;
    private readonly CancellationTokenSource lifetime = new();
    private bool dirty = true, shown, busy, scheduled, disposed, writing, closeAfterOperation;
    internal CancellationToken Token => lifetime.Token;
    internal bool IsBusy => busy;
    internal bool IsWriting => writing;

    internal FormDataRefresh(Form form, LibraryData interests, Func<Task> reload, Action<LibraryData>? invalidate = null,
        bool disableContent = true)
    {
        this.form = form;
        this.interests = interests;
        this.reload = reload;
        this.invalidate = invalidate;
        this.disableContent = disableContent;
        owners.Add(form, this);
        form.Shown += OnShown;
        form.Activated += OnActivated;
        form.EnabledChanged += OnAvailabilityChanged;
        form.VisibleChanged += OnAvailabilityChanged;
        form.FormClosing += OnClosing;
        form.FormClosed += OnClosed;
        form.Disposed += OnDisposed;
        LibraryChanges.Changed += OnChanged;
    }

    private void OnShown(object? sender, EventArgs e) { shown = true; Schedule(); }
    private void OnActivated(object? sender, EventArgs e)
    {
        // Returning to a data window also picks up changes made in another app instance.
        // Ignore activation caused by our own load/save dialogs to avoid retry loops.
        if (disposed || busy || interests == LibraryData.None) return;
        invalidate?.Invoke(interests);
        dirty = true;
        Schedule();
    }
    private void OnAvailabilityChanged(object? sender, EventArgs e) => Schedule();

    internal Task RefreshForNavigationAsync()
    {
        if (disposed || busy || interests == LibraryData.None) return Task.CompletedTask;
        // Re-entering a cached page must also invalidate lookup data, e.g. the
        // borrowing form's student list and outstanding-loan counts.
        invalidate?.Invoke(interests);
        return RefreshAsync();
    }
    private void OnClosing(object? sender, FormClosingEventArgs e)
    {
        if (writing)
        {
            e.Cancel = true;
            MessageBox.Show(form, "Please wait for the current save operation to finish.", "Operation in progress",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
    private void OnDisposed(object? sender, EventArgs e) => Dispose();
    private void OnClosed(object? sender, FormClosedEventArgs e) => Dispose();
    private void OnChanged(LibraryData data, Form? source)
    {
        if ((data & interests) == 0 || disposed || ReferenceEquals(source, form)) return;
        if (form.InvokeRequired)
        {
            try { form.BeginInvoke(new Action(() => OnChanged(data, source))); }
            catch (InvalidOperationException error) { if (!disposed) ApplicationDiagnostics.Record("Queue committed-change refresh", error); }
            return;
        }
        invalidate?.Invoke(data);
        dirty = true;
        Schedule();
    }

    private void Schedule()
    {
        if (disposed || !shown || busy || scheduled || !dirty || !form.Visible || !form.Enabled) return;
        scheduled = true;
        form.BeginInvoke(new Action(async () =>
        {
            scheduled = false;
            if (!disposed && dirty && form.Visible && form.Enabled) await RefreshAsync();
        }));
    }

    internal async Task RefreshAsync()
    {
        if (disposed || busy) { dirty = true; return; }
        dirty = false;
        bool success = await RunCoreAsync(reload, false, true);
        // A failed load remains retryable on the next activation, without a retry loop.
        if (!success) dirty = true;
        else Schedule(); // One more pass only if a change arrived while reading.
    }

    internal async Task RunAsync(Func<Task> operation, bool writes = false)
    {
        if (disposed || busy) return; // Prevent repeated clicks/overlapping commands.
        await RunCoreAsync(operation, writes, false);
        if (closeAfterOperation && !disposed) { form.Close(); return; }
        Schedule();
    }

    internal void CloseWhenFinished() => closeAfterOperation = true;

    private async Task<bool> RunCoreAsync(Func<Task> action, bool writes, bool preserveGridState)
    {
        busy = true;
        writing = writes;
        // Catalogs can keep their content visible/enabled and guard only their write actions.
        // Existing transaction forms retain their original whole-content lock by default.
        var enabled = form.Controls.Cast<Control>().Where(_ => disableContent).Select(c => (Control: c, c.Enabled)).ToArray();
        var views = preserveGridState ? Descendants(form).OfType<DataGridView>().Select(GridViewState.Capture).ToArray() : [];
        try
        {
            foreach (var item in enabled) item.Control.Enabled = false;
            form.UseWaitCursor = true;
            await action();
            if (!disposed) foreach (var view in views) view.Restore();
            return true;
        }
        catch (OperationCanceledException) when (lifetime.IsCancellationRequested) { return false; }
        catch (Exception ex)
        {
            if (!disposed) MessageBox.Show(form, ApplicationDiagnostics.FailureMessage(ex, writes ? "Save operation" : "Load operation"), writes ? "Unable to save changes" : "Unable to load data",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
        finally
        {
            busy = writing = false;
            if (!disposed)
            {
                foreach (var item in enabled) if (!item.Control.IsDisposed) item.Control.Enabled = item.Enabled;
                form.UseWaitCursor = false;
            }
        }
    }

    private static IEnumerable<Control> Descendants(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            yield return child;
            foreach (var nested in Descendants(child)) yield return nested;
        }
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        owners.Remove(form);
        lifetime.Cancel();
        LibraryChanges.Changed -= OnChanged;
        form.Shown -= OnShown;
        form.Activated -= OnActivated;
        form.EnabledChanged -= OnAvailabilityChanged;
        form.VisibleChanged -= OnAvailabilityChanged;
        form.FormClosing -= OnClosing;
        form.FormClosed -= OnClosed;
        form.Disposed -= OnDisposed;
        // In-flight commands may still be observing the token; no timer/resources remain subscribed.
    }

    private sealed record GridViewState(DataGridView Grid, string? KeyColumn, object? Key,
        string? SortColumn, SortOrder SortOrder, int FirstRow, int HorizontalOffset)
    {
        internal static GridViewState Capture(DataGridView grid)
        {
            string? key = new[] { "BorrowID", "UserID", "BookID", "Title" }.FirstOrDefault(grid.Columns.Contains);
            object? value = key != null && grid.CurrentRow != null ? grid.CurrentRow.Cells[key].Value : null;
            return new(grid, key, value, grid.SortedColumn?.Name, grid.SortOrder,
                grid.FirstDisplayedScrollingRowIndex, grid.HorizontalScrollingOffset);
        }
        internal void Restore()
        {
            if (Grid.IsDisposed) return;
            if (SortColumn != null && SortOrder != SortOrder.None && Grid.Columns.Contains(SortColumn))
                Grid.Sort(Grid.Columns[SortColumn]!, SortOrder == SortOrder.Ascending ? ListSortDirection.Ascending : ListSortDirection.Descending);
            if (KeyColumn != null && Key != null && Grid.Columns.Contains(KeyColumn))
            {
                foreach (DataGridViewRow row in Grid.Rows)
                    if (!row.IsNewRow && Equals(row.Cells[KeyColumn].Value, Key))
                    {
                        var cell = row.Cells.Cast<DataGridViewCell>().FirstOrDefault(c => c.Visible);
                        if (cell != null) Grid.CurrentCell = cell;
                        break;
                    }
            }
            if (FirstRow >= 0 && Grid.RowCount > 0)
                Grid.FirstDisplayedScrollingRowIndex = Math.Min(FirstRow, Grid.RowCount - 1);
            Grid.HorizontalScrollingOffset = HorizontalOffset;
        }
    }
}
