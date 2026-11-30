using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Library_Management_System_v0._1.Helpers;

/// <summary>Batches a short synchronous update of a visible container and its children.</summary>
/// <remarks>Keep the owner visible; dispose before any await, modal dialog or message loop.</remarks>
internal sealed class ControlRedrawScope : IDisposable
{
    private sealed class State { internal int Depth; internal nint Handle; }
    private static readonly ConditionalWeakTable<Control, State> states = new();
    private Control? owner;
    private readonly State? state;

    internal ControlRedrawScope(Control control)
    {
        // Never create a native handle or expose a hidden/Designer control just to batch paint.
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || control.Site?.DesignMode == true ||
            control.IsDisposed || !control.IsHandleCreated || !control.Visible) return;
        owner = control;
        state = states.GetValue(control, _ => new State());
        if (state.Depth++ == 0)
        {
            state.Handle = control.Handle;
            SendMessage(state.Handle, 0x000B /* WM_SETREDRAW */, 0, 0);
        }
    }

    public void Dispose()
    {
        Control? control = owner;
        owner = null;
        if (control is null || state is null || --state.Depth != 0) return;
        if (control.IsDisposed || !control.IsHandleCreated || control.Handle != state.Handle) return;
        SendMessage(state.Handle, 0x000B, 1, 0);
        // Queue one complete repaint, including child/native borders, after layout has settled.
        RedrawWindow(state.Handle, 0, 0, 0x0001 | 0x0004 | 0x0080 | 0x0400);
    }

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern nint SendMessage(nint window, uint message, nint wParam, nint lParam);
    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool RedrawWindow(nint window, nint rectangle, nint region, uint flags);
}
