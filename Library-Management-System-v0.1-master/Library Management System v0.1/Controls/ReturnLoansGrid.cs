using System.ComponentModel;

namespace Library_Management_System_v0._1.Controls;

/// <summary>Designer-defined active-loan columns, protected from outer Guna serialization.</summary>
public partial class ReturnLoansGrid : Guna.UI2.WinForms.Guna2DataGridView
{
    public ReturnLoansGrid() { InitializeComponent(); }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new DataGridViewColumnCollection Columns => base.Columns;
}
