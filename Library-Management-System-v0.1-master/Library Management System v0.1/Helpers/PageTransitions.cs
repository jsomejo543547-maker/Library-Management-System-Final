namespace Library_Management_System_v0._1.Helpers;

/// <summary>Reveals an existing Designer-defined page after its native size/layout is ready.</summary>
internal static class PageTransitions
{
    internal static void Show(Control host, Control next, Control? previous)
    {
        using var redraw = new ControlRedrawScope(host);
        host.SuspendLayout();
        try
        {
            if (next.Parent != host) host.Controls.Add(next);
            if (!next.Visible)
            {
                // Establish DPI/native handles while the page is still hidden, then size it
                // to the host. Dock/AutoScroll get their final pass before painting resumes.
                _ = next.Handle;
                if (next is ContainerControl container) container.PerformAutoScale();
                Padding padding = host.Padding;
                next.Bounds = new Rectangle(padding.Left, padding.Top,
                    Math.Max(1, host.ClientSize.Width - padding.Horizontal),
                    Math.Max(1, host.ClientSize.Height - padding.Vertical));
                next.PerformLayout();
            }
            next.BringToFront();
            next.Show();
            if (previous is not null && !previous.IsDisposed && previous != next) previous.Hide();
        }
        finally { host.ResumeLayout(true); }
    }
}
