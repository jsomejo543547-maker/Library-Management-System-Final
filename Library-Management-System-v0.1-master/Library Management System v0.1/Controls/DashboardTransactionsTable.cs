using System.ComponentModel;
namespace Library_Management_System_v0._1.Controls;

/// <summary>Designer-defined transaction table; constructing it never accesses the database.</summary>
public partial class DashboardTransactionsTable : UserControl
{
    public DashboardTransactionsTable() { InitializeComponent(); }
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Guna.UI2.WinForms.Guna2DataGridView Grid => grid;
}
