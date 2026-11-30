#nullable disable
namespace Library_Management_System_v0._1.Controls;

partial class StudentGridView
{
    private DataGridViewTextBoxColumn colUserID;
    private DataGridViewTextBoxColumn colFullName;
    private DataGridViewTextBoxColumn colUsername;
    private DataGridViewTextBoxColumn colBorrowed;

    private void InitializeComponent()
    {
        colUserID = new DataGridViewTextBoxColumn();
        colFullName = new DataGridViewTextBoxColumn();
        colUsername = new DataGridViewTextBoxColumn();
        colBorrowed = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)this).BeginInit();
            AutoGenerateColumns = false;
            base.Columns.AddRange(new DataGridViewColumn[] { colUserID, colFullName, colUsername, colBorrowed });
            colUserID.Name = "UserID";
            colUserID.DataPropertyName = "UserID";
            colUserID.HeaderText = "User ID";
            colUserID.Visible = false;
            colUserID.ReadOnly = true;
            colFullName.Name = "FullName";
            colFullName.DataPropertyName = "FullName";
            colFullName.HeaderText = "Student accounts";
            colFullName.FillWeight = 45F;
            colFullName.MinimumWidth = 180;
            colFullName.ReadOnly = true;
            colUsername.Name = "Username";
            colUsername.DataPropertyName = "Username";
            colUsername.HeaderText = "Username";
            colUsername.FillWeight = 35F;
            colUsername.MinimumWidth = 130;
            colUsername.ReadOnly = true;
            colBorrowed.Name = "Borrowed";
            colBorrowed.DataPropertyName = "Borrowed";
            colBorrowed.HeaderText = "Borrowed";
            colBorrowed.FillWeight = 20F;
            colBorrowed.MinimumWidth = 90;
            colBorrowed.ReadOnly = true;
        ColumnHeadersVisible = true;
        ((System.ComponentModel.ISupportInitialize)this).EndInit();
    }
}
