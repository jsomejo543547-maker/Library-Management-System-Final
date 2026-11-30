using System.ComponentModel;
namespace Library_Management_System_v0._1.Controls;
public class DashboardScrollPanel : Panel
{
    private bool compositeChildren;
    public DashboardScrollPanel() => DoubleBuffered = true;
    [Category("Behavior"), DefaultValue(false)]
    public bool CompositeChildren
    {
        get => compositeChildren;
        set
        {
            if (compositeChildren == value) return;
            compositeChildren = value;
            if (IsHandleCreated && !DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime) RecreateHandle();
        }
    }
    protected override CreateParams CreateParams
    {
        get
        {
            var parameters = base.CreateParams;
            if (compositeChildren && !DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime &&
                (parameters.ClassStyle & 0x00E0) == 0)
                parameters.ExStyle |= 0x02000000; // Compose this page host and its native children together.
            return parameters;
        }
    }
}
