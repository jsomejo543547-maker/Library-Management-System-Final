using System.ComponentModel;
namespace Library_Management_System_v0._1.Controls;

/// <summary>Static column metadata, protected from Guna's outer Designer serialization.</summary>
public partial class DashboardTransactionsGrid : Guna.UI2.WinForms.Guna2DataGridView
{
    public DashboardTransactionsGrid() { InitializeComponent(); }
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new DataGridViewColumnCollection Columns => base.Columns;
}
