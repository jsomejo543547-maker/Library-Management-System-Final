using System.ComponentModel;

namespace Library_Management_System_v0._1.Controls;

/// <summary>Paints a gradient sidebar and its transparent child controls together.</summary>
public class DashboardSidebarPanel : Guna.UI2.WinForms.Guna2GradientPanel
{
    public DashboardSidebarPanel() => DoubleBuffered = true;

    protected override CreateParams CreateParams
    {
        get
        {
            var parameters = base.CreateParams;
            if (!DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime &&
                (parameters.ClassStyle & 0x00E0) == 0)
                parameters.ExStyle |= 0x02000000; // WS_EX_COMPOSITED for this sidebar subtree only.
            return parameters;
        }
    }
}
