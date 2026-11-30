#nullable disable
namespace Library_Management_System_v0._1.Controls
{
    partial class DashboardTransactionsGrid
    {
        private void InitializeComponent()
        {
            DataGridViewCellStyle transactionDateStyle = new DataGridViewCellStyle();
            recentBorrowID = new DataGridViewTextBoxColumn();
            recentEventTime = new DataGridViewTextBoxColumn();
            recentAction = new DataGridViewTextBoxColumn();
            recentTitle = new DataGridViewTextBoxColumn();
            recentBorrower = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)this).BeginInit();
            recentBorrowID.Name = "recentBorrowID";
            recentBorrowID.HeaderText = "Borrow ID";
            recentBorrowID.DataPropertyName = "BorrowID";
            recentBorrowID.FillWeight = 15F;
            recentBorrowID.MinimumWidth = 88;
            recentBorrowID.ReadOnly = true;
            recentEventTime.Name = "recentEventTime";
            recentEventTime.HeaderText = "Event time";
            recentEventTime.DataPropertyName = "EventTime";
            recentEventTime.FillWeight = 23F;
            recentEventTime.MinimumWidth = 138;
            recentEventTime.ReadOnly = true;
            recentAction.Name = "recentAction";
            recentAction.HeaderText = "Action";
            recentAction.DataPropertyName = "Action";
            recentAction.FillWeight = 16F;
            recentAction.MinimumWidth = 82;
            recentAction.ReadOnly = true;
            recentTitle.Name = "recentTitle";
            recentTitle.HeaderText = "Book title";
            recentTitle.DataPropertyName = "Title";
            recentTitle.FillWeight = 28F;
            recentTitle.MinimumWidth = 145;
            recentTitle.ReadOnly = true;
            recentBorrower.Name = "recentBorrower";
            recentBorrower.HeaderText = "Borrower";
            recentBorrower.DataPropertyName = "Borrower";
            recentBorrower.FillWeight = 23F;
            recentBorrower.MinimumWidth = 120;
            recentBorrower.ReadOnly = true;
            transactionDateStyle.Format = "MMM d, yyyy\nh:mm tt";
            transactionDateStyle.WrapMode = DataGridViewTriState.True;
            recentEventTime.DefaultCellStyle = transactionDateStyle;
            base.Columns.AddRange(new DataGridViewColumn[] { recentBorrowID, recentEventTime, recentAction, recentTitle, recentBorrower });
            AutoGenerateColumns = false;
            ((System.ComponentModel.ISupportInitialize)this).EndInit();
        }
        private DataGridViewTextBoxColumn recentBorrowID;
        private DataGridViewTextBoxColumn recentEventTime;
        private DataGridViewTextBoxColumn recentAction;
        private DataGridViewTextBoxColumn recentTitle;
        private DataGridViewTextBoxColumn recentBorrower;
    }
}

