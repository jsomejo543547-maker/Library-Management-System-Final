#nullable disable
namespace Library_Management_System_v0._1.Controls
{
    partial class DashboardTransactionsTable
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            grid = new DashboardTransactionsGrid();
            headerLayout = new TableLayoutPanel();
            headerBorrowId = new Label();
            headerEventTime = new Label();
            headerAction = new Label();
            headerBookTitle = new Label();
            headerBorrower = new Label();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            headerLayout.SuspendLayout();
            SuspendLayout();
            // 
            // grid
            // 
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeColumns = false;
            grid.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(243, 230, 213);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(128, 0, 32);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(243, 230, 213);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(128, 0, 32);
            grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersVisible = false;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(43, 11, 20);
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 6, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(249, 227, 232);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(128, 0, 32);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            grid.DefaultCellStyle = dataGridViewCellStyle2;
            grid.Dock = DockStyle.Fill;
            grid.GridColor = Color.FromArgb(240, 226, 213);
            grid.Location = new Point(0, 38);
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 42;
            grid.Size = new Size(697, 242);
            grid.TabIndex = 0;
            grid.ThemeStyle.GridColor = Color.FromArgb(240, 226, 213);
            grid.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(243, 230, 213);
            grid.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.ThemeStyle.HeaderStyle.ForeColor = Color.FromArgb(128, 0, 32);
            grid.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ThemeStyle.HeaderStyle.Height = 40;
            grid.ThemeStyle.ReadOnly = true;
            grid.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9.5F);
            grid.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(43, 11, 20);
            grid.ThemeStyle.RowsStyle.Height = 42;
            grid.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(249, 227, 232);
            grid.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(43, 11, 20);
            // 
            // headerLayout
            // 
            headerLayout.BackColor = Color.FromArgb(243, 230, 213);
            headerLayout.ColumnCount = 5;
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23F));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23F));
            headerLayout.Controls.Add(headerBorrowId, 0, 0);
            headerLayout.Controls.Add(headerEventTime, 1, 0);
            headerLayout.Controls.Add(headerAction, 2, 0);
            headerLayout.Controls.Add(headerBookTitle, 3, 0);
            headerLayout.Controls.Add(headerBorrower, 4, 0);
            headerLayout.Dock = DockStyle.Top;
            headerLayout.Location = new Point(0, 0);
            headerLayout.Margin = new Padding(0);
            headerLayout.Name = "headerLayout";
            headerLayout.RowCount = 1;
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            headerLayout.Size = new Size(697, 40);
            headerLayout.TabIndex = 1;
            // 
            // headerBorrowId
            // 
            headerBorrowId.AccessibleRole = AccessibleRole.ColumnHeader;
            headerBorrowId.BackColor = Color.Transparent;
            headerBorrowId.Dock = DockStyle.Fill;
            headerBorrowId.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            headerBorrowId.ForeColor = Color.FromArgb(128, 0, 32);
            headerBorrowId.Location = new Point(0, 0);
            headerBorrowId.Margin = new Padding(0);
            headerBorrowId.Name = "headerBorrowId";
            headerBorrowId.Padding = new Padding(8, 0, 6, 0);
            headerBorrowId.Size = new Size(99, 38);
            headerBorrowId.TabIndex = 0;
            headerBorrowId.Text = "Borrow ID";
            headerBorrowId.TextAlign = ContentAlignment.MiddleLeft;
            headerBorrowId.UseMnemonic = false;
            // 
            // headerEventTime
            // 
            headerEventTime.AccessibleRole = AccessibleRole.ColumnHeader;
            headerEventTime.BackColor = Color.Transparent;
            headerEventTime.Dock = DockStyle.Fill;
            headerEventTime.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            headerEventTime.ForeColor = Color.FromArgb(128, 0, 32);
            headerEventTime.Location = new Point(99, 0);
            headerEventTime.Margin = new Padding(0);
            headerEventTime.Name = "headerEventTime";
            headerEventTime.Padding = new Padding(8, 0, 6, 0);
            headerEventTime.Size = new Size(152, 38);
            headerEventTime.TabIndex = 1;
            headerEventTime.Text = "Event time";
            headerEventTime.TextAlign = ContentAlignment.MiddleLeft;
            headerEventTime.UseMnemonic = false;
            // 
            // headerAction
            // 
            headerAction.AccessibleRole = AccessibleRole.ColumnHeader;
            headerAction.BackColor = Color.Transparent;
            headerAction.Dock = DockStyle.Fill;
            headerAction.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            headerAction.ForeColor = Color.FromArgb(128, 0, 32);
            headerAction.Location = new Point(251, 0);
            headerAction.Margin = new Padding(0);
            headerAction.Name = "headerAction";
            headerAction.Padding = new Padding(8, 0, 6, 0);
            headerAction.Size = new Size(106, 38);
            headerAction.TabIndex = 2;
            headerAction.Text = "Action";
            headerAction.TextAlign = ContentAlignment.MiddleLeft;
            headerAction.UseMnemonic = false;
            // 
            // headerBookTitle
            // 
            headerBookTitle.AccessibleRole = AccessibleRole.ColumnHeader;
            headerBookTitle.BackColor = Color.Transparent;
            headerBookTitle.Dock = DockStyle.Fill;
            headerBookTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            headerBookTitle.ForeColor = Color.FromArgb(128, 0, 32);
            headerBookTitle.Location = new Point(357, 0);
            headerBookTitle.Margin = new Padding(0);
            headerBookTitle.Name = "headerBookTitle";
            headerBookTitle.Padding = new Padding(8, 0, 6, 0);
            headerBookTitle.Size = new Size(185, 38);
            headerBookTitle.TabIndex = 3;
            headerBookTitle.Text = "Book title";
            headerBookTitle.TextAlign = ContentAlignment.MiddleLeft;
            headerBookTitle.UseMnemonic = false;
            // 
            // headerBorrower
            // 
            headerBorrower.AccessibleRole = AccessibleRole.ColumnHeader;
            headerBorrower.BackColor = Color.Transparent;
            headerBorrower.Dock = DockStyle.Fill;
            headerBorrower.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            headerBorrower.ForeColor = Color.FromArgb(128, 0, 32);
            headerBorrower.Location = new Point(542, 0);
            headerBorrower.Margin = new Padding(0);
            headerBorrower.Name = "headerBorrower";
            headerBorrower.Padding = new Padding(8, 0, 6, 0);
            headerBorrower.Size = new Size(155, 38);
            headerBorrower.TabIndex = 4;
            headerBorrower.Text = "Borrower";
            headerBorrower.TextAlign = ContentAlignment.MiddleLeft;
            headerBorrower.UseMnemonic = false;
            // 
            // DashboardTransactionsTable
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            BackColor = Color.White;
            Controls.Add(grid);
            Controls.Add(headerLayout);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            Margin = new Padding(0);
            Name = "DashboardTransactionsTable";
            Size = new Size(697, 280);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            headerLayout.ResumeLayout(false);
            ResumeLayout(false);
        }
        private TableLayoutPanel headerLayout;
        private Label headerBorrowId;
        private Label headerEventTime;
        private Label headerAction;
        private Label headerBookTitle;
        private Label headerBorrower;
        private DashboardTransactionsGrid grid;
    }
}

