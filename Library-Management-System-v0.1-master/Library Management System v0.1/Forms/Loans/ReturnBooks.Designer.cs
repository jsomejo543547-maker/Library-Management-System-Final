#nullable disable
namespace Library_Management_System_v0._1.Forms.Loans
{
    partial class ReturnBooks
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel rootLayout;
        private TableLayoutPanel headerLayout;
        private Guna.UI2.WinForms.Guna2ComboBox cmbLoanFilter;
        private Label designHeading;
        private Label designSubtitle;
        private TableLayoutPanel bodyLayout;
        private Guna.UI2.WinForms.Guna2Panel recordsCard;
        private TableLayoutPanel recordsLayout;
        private Label lblRecordsHeading;
        private Label lblRecordsCount;
        private ReturnLoansGrid dgvBorrowRecords;
        private Panel recordsViewport;
        private Label lblEmptyState;
        private Guna.UI2.WinForms.Guna2Panel detailCard;
        private TableLayoutPanel detailLayout;
        private Label lblDetailHeading;
        private Panel panelUnselected;
        private Label lblUnselected;
        private Panel panelSelected;
        private Label lblSelectedTitle;
        private Label lblSelectedStudent;
        private Label lblSelectedBorrowed;
        private Label lblDueDateCaption;
        private RoundedDatePicker dtpDueDate;
        private RoundedButton btnUpdateDueDate;
        private RoundedButton btnReturn;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            rootLayout = new TableLayoutPanel();
            headerLayout = new TableLayoutPanel();
            designHeading = new Label();
            designSubtitle = new Label();
            cmbLoanFilter = new Guna.UI2.WinForms.Guna2ComboBox();
            bodyLayout = new TableLayoutPanel();
            recordsCard = new Guna.UI2.WinForms.Guna2Panel();
            recordsLayout = new TableLayoutPanel();
            lblRecordsHeading = new Label();
            lblRecordsCount = new Label();
            recordsViewport = new Panel();
            dgvBorrowRecords = new ReturnLoansGrid();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
            lblEmptyState = new Label();
            detailCard = new Guna.UI2.WinForms.Guna2Panel();
            detailLayout = new TableLayoutPanel();
            lblDetailHeading = new Label();
            panelUnselected = new Panel();
            lblUnselected = new Label();
            panelSelected = new Panel();
            lblSelectedBorrowed = new Label();
            lblSelectedStudent = new Label();
            lblSelectedTitle = new Label();
            lblDueDateCaption = new Label();
            dtpDueDate = new RoundedDatePicker();
            btnUpdateDueDate = new RoundedButton();
            btnReturn = new RoundedButton();
            rootLayout.SuspendLayout();
            headerLayout.SuspendLayout();
            bodyLayout.SuspendLayout();
            recordsCard.SuspendLayout();
            recordsLayout.SuspendLayout();
            recordsViewport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowRecords).BeginInit();
            detailCard.SuspendLayout();
            detailLayout.SuspendLayout();
            panelUnselected.SuspendLayout();
            panelSelected.SuspendLayout();
            SuspendLayout();
            // 
            // rootLayout
            // 
            rootLayout.BackColor = Color.FromArgb(255, 249, 242);
            rootLayout.ColumnCount = 1;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(headerLayout, 0, 0);
            rootLayout.Controls.Add(bodyLayout, 0, 1);
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Location = new Point(0, 0);
            rootLayout.Margin = new Padding(0);
            rootLayout.Name = "rootLayout";
            rootLayout.Padding = new Padding(35, 30, 35, 28);
            rootLayout.RowCount = 2;
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 105F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.Size = new Size(1400, 845);
            rootLayout.TabIndex = 0;
            // 
            // headerLayout
            // 
            headerLayout.BackColor = Color.FromArgb(255, 249, 242);
            headerLayout.ColumnCount = 2;
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 270F));
            headerLayout.Controls.Add(designHeading, 0, 0);
            headerLayout.Controls.Add(designSubtitle, 0, 1);
            headerLayout.Controls.Add(cmbLoanFilter, 1, 0);
            headerLayout.Dock = DockStyle.Fill;
            headerLayout.Location = new Point(35, 30);
            headerLayout.Margin = new Padding(0, 0, 0, 22);
            headerLayout.Name = "headerLayout";
            headerLayout.RowCount = 2;
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            headerLayout.Size = new Size(1330, 83);
            headerLayout.TabIndex = 0;
            // 
            // designHeading
            // 
            designHeading.AutoEllipsis = true;
            designHeading.Dock = DockStyle.Fill;
            designHeading.Font = new Font("Georgia", 26F, FontStyle.Bold);
            designHeading.ForeColor = Color.FromArgb(128, 0, 32);
            designHeading.Location = new Point(0, 0);
            designHeading.Margin = new Padding(0);
            designHeading.Name = "designHeading";
            designHeading.Size = new Size(1060, 52);
            designHeading.TabIndex = 0;
            designHeading.Text = "Returns & due dates";
            designHeading.TextAlign = ContentAlignment.MiddleLeft;
            designHeading.UseMnemonic = false;
            // 
            // designSubtitle
            // 
            designSubtitle.AutoEllipsis = true;
            designSubtitle.Dock = DockStyle.Fill;
            designSubtitle.Font = new Font("Segoe UI", 10F);
            designSubtitle.ForeColor = Color.FromArgb(125, 85, 96);
            designSubtitle.Location = new Point(2, 52);
            designSubtitle.Margin = new Padding(2, 0, 0, 0);
            designSubtitle.Name = "designSubtitle";
            designSubtitle.Size = new Size(1058, 31);
            designSubtitle.TabIndex = 1;
            designSubtitle.Text = "Select a record to extend its due date or mark the book as returned.";
            designSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbLoanFilter
            // 
            cmbLoanFilter.AccessibleName = "Filter active loans";
            cmbLoanFilter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbLoanFilter.BackColor = Color.FromArgb(255, 249, 242);
            cmbLoanFilter.BorderColor = Color.FromArgb(227, 203, 184);
            cmbLoanFilter.BorderRadius = 9;
            cmbLoanFilter.CustomizableEdges = customizableEdges1;
            cmbLoanFilter.DrawMode = DrawMode.OwnerDrawFixed;
            cmbLoanFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLoanFilter.FocusedColor = Color.FromArgb(128, 0, 32);
            cmbLoanFilter.FocusedState.BorderColor = Color.FromArgb(128, 0, 32);
            cmbLoanFilter.Font = new Font("Segoe UI", 10F);
            cmbLoanFilter.ForeColor = Color.FromArgb(128, 0, 32);
            cmbLoanFilter.ItemHeight = 49;
            cmbLoanFilter.Items.AddRange(new object[] { "All active loans", "Overdue loans", "Due in next 7 days" });
            cmbLoanFilter.Location = new Point(1078, 10);
            cmbLoanFilter.Margin = new Padding(18, 10, 0, 0);
            cmbLoanFilter.Name = "cmbLoanFilter";
            headerLayout.SetRowSpan(cmbLoanFilter, 2);
            cmbLoanFilter.ShadowDecoration.CustomizableEdges = customizableEdges2;
            cmbLoanFilter.Size = new Size(252, 55);
            cmbLoanFilter.TabIndex = 0;
            cmbLoanFilter.SelectedIndexChanged += cmbLoanFilter_SelectedIndexChanged;
            // 
            // bodyLayout
            // 
            bodyLayout.BackColor = Color.FromArgb(255, 249, 242);
            bodyLayout.ColumnCount = 2;
            bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            bodyLayout.Controls.Add(recordsCard, 0, 0);
            bodyLayout.Controls.Add(detailCard, 1, 0);
            bodyLayout.Dock = DockStyle.Fill;
            bodyLayout.Location = new Point(35, 135);
            bodyLayout.Margin = new Padding(0);
            bodyLayout.Name = "bodyLayout";
            bodyLayout.RowCount = 1;
            bodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            bodyLayout.Size = new Size(1330, 682);
            bodyLayout.TabIndex = 1;
            // 
            // recordsCard
            // 
            recordsCard.BorderColor = Color.FromArgb(227, 203, 184);
            recordsCard.BorderRadius = 12;
            recordsCard.Controls.Add(recordsLayout);
            recordsCard.CustomizableEdges = customizableEdges3;
            recordsCard.Dock = DockStyle.Fill;
            recordsCard.FillColor = Color.White;
            recordsCard.Location = new Point(0, 0);
            recordsCard.Margin = new Padding(0, 0, 22, 0);
            recordsCard.Name = "recordsCard";
            recordsCard.Padding = new Padding(22, 18, 22, 18);
            recordsCard.ShadowDecoration.CustomizableEdges = customizableEdges4;
            recordsCard.Size = new Size(909, 682);
            recordsCard.TabIndex = 0;
            // 
            // recordsLayout
            // 
            recordsLayout.BackColor = Color.White;
            recordsLayout.ColumnCount = 2;
            recordsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            recordsLayout.ColumnStyles.Add(new ColumnStyle());
            recordsLayout.Controls.Add(lblRecordsHeading, 0, 0);
            recordsLayout.Controls.Add(lblRecordsCount, 1, 0);
            recordsLayout.Controls.Add(recordsViewport, 0, 1);
            recordsLayout.Dock = DockStyle.Fill;
            recordsLayout.Location = new Point(22, 18);
            recordsLayout.Margin = new Padding(0);
            recordsLayout.Name = "recordsLayout";
            recordsLayout.RowCount = 2;
            recordsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            recordsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            recordsLayout.Size = new Size(865, 646);
            recordsLayout.TabIndex = 0;
            // 
            // lblRecordsHeading
            // 
            lblRecordsHeading.AutoEllipsis = true;
            lblRecordsHeading.Dock = DockStyle.Fill;
            lblRecordsHeading.Font = new Font("Georgia", 17F, FontStyle.Bold);
            lblRecordsHeading.ForeColor = Color.FromArgb(128, 0, 32);
            lblRecordsHeading.Location = new Point(0, 0);
            lblRecordsHeading.Margin = new Padding(0);
            lblRecordsHeading.Name = "lblRecordsHeading";
            lblRecordsHeading.Size = new Size(860, 52);
            lblRecordsHeading.TabIndex = 0;
            lblRecordsHeading.Text = "Active borrowing records";
            lblRecordsHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRecordsCount
            // 
            lblRecordsCount.AutoSize = true;
            lblRecordsCount.Dock = DockStyle.Fill;
            lblRecordsCount.ForeColor = Color.FromArgb(125, 85, 96);
            lblRecordsCount.Location = new Point(865, 0);
            lblRecordsCount.Margin = new Padding(5, 0, 0, 0);
            lblRecordsCount.Name = "lblRecordsCount";
            lblRecordsCount.Size = new Size(1, 52);
            lblRecordsCount.TabIndex = 1;
            lblRecordsCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // recordsViewport
            // 
            recordsViewport.BackColor = Color.White;
            recordsLayout.SetColumnSpan(recordsViewport, 2);
            recordsViewport.Controls.Add(dgvBorrowRecords);
            recordsViewport.Controls.Add(lblEmptyState);
            recordsViewport.Dock = DockStyle.Fill;
            recordsViewport.Location = new Point(0, 52);
            recordsViewport.Margin = new Padding(0);
            recordsViewport.Name = "recordsViewport";
            recordsViewport.Size = new Size(865, 594);
            recordsViewport.TabIndex = 2;
            // 
            // dgvBorrowRecords
            // 
            dgvBorrowRecords.AllowUserToAddRows = false;
            dgvBorrowRecords.AllowUserToDeleteRows = false;
            dgvBorrowRecords.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.White;
            dgvBorrowRecords.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(243, 230, 213);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(128, 0, 32);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(243, 230, 213);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(128, 0, 32);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvBorrowRecords.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvBorrowRecords.ColumnHeadersHeight = 50;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(43, 11, 20);
            dataGridViewCellStyle3.Padding = new Padding(7, 3, 7, 3);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(249, 227, 232);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(43, 11, 20);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvBorrowRecords.DefaultCellStyle = dataGridViewCellStyle3;
            dgvBorrowRecords.Dock = DockStyle.Fill;
            dgvBorrowRecords.Font = new Font("Segoe UI", 10F);
            dgvBorrowRecords.GridColor = Color.FromArgb(240, 226, 213);
            dgvBorrowRecords.Location = new Point(0, 0);
            dgvBorrowRecords.Margin = new Padding(4);
            dgvBorrowRecords.MultiSelect = false;
            dgvBorrowRecords.Name = "dgvBorrowRecords";
            dgvBorrowRecords.ReadOnly = true;
            dgvBorrowRecords.RowHeadersVisible = false;
            dgvBorrowRecords.RowHeadersWidth = 51;
            dgvBorrowRecords.RowTemplate.Height = 58;
            dgvBorrowRecords.Size = new Size(865, 594);
            dgvBorrowRecords.TabIndex = 2;
            dgvBorrowRecords.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvBorrowRecords.ThemeStyle.GridColor = Color.FromArgb(240, 226, 213);
            dgvBorrowRecords.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(243, 230, 213);
            dgvBorrowRecords.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvBorrowRecords.ThemeStyle.HeaderStyle.ForeColor = Color.FromArgb(128, 0, 32);
            dgvBorrowRecords.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBorrowRecords.ThemeStyle.HeaderStyle.Height = 50;
            dgvBorrowRecords.ThemeStyle.ReadOnly = true;
            dgvBorrowRecords.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9.5F);
            dgvBorrowRecords.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(43, 11, 20);
            dgvBorrowRecords.ThemeStyle.RowsStyle.Height = 58;
            dgvBorrowRecords.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(249, 227, 232);
            dgvBorrowRecords.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(43, 11, 20);
            dgvBorrowRecords.CellClick += dgvBorrowRecords_CellClick;
            dgvBorrowRecords.SelectionChanged += dgvBorrowRecords_SelectionChanged;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.DataPropertyName = "BorrowID";
            dataGridViewTextBoxColumn1.HeaderText = "Borrow ID";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            dataGridViewTextBoxColumn1.Visible = false;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.DataPropertyName = "BookID";
            dataGridViewTextBoxColumn2.HeaderText = "Book ID";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            dataGridViewTextBoxColumn2.Visible = false;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.DataPropertyName = "Title";
            dataGridViewTextBoxColumn3.FillWeight = 463.020844F;
            dataGridViewTextBoxColumn3.HeaderText = "Book";
            dataGridViewTextBoxColumn3.MinimumWidth = 175;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.DataPropertyName = "StudentID";
            dataGridViewTextBoxColumn4.FillWeight = 28.6631927F;
            dataGridViewTextBoxColumn4.HeaderText = "Student ID";
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            dataGridViewTextBoxColumn4.Visible = false;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.DataPropertyName = "StudentName";
            dataGridViewTextBoxColumn5.FillWeight = 25F;
            dataGridViewTextBoxColumn5.HeaderText = "Student";
            dataGridViewTextBoxColumn5.MinimumWidth = 120;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.DataPropertyName = "BorrowDate";
            dataGridViewTextBoxColumn6.FillWeight = 28.6631927F;
            dataGridViewTextBoxColumn6.HeaderText = "Borrowed";
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            dataGridViewTextBoxColumn6.Visible = false;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.DataPropertyName = "DueDate";
            dataGridViewCellStyle4.Format = "MMM dd, yyyy";
            dataGridViewTextBoxColumn7.DefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewTextBoxColumn7.FillWeight = 20F;
            dataGridViewTextBoxColumn7.HeaderText = "Due date";
            dataGridViewTextBoxColumn7.MinimumWidth = 110;
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.DataPropertyName = "ReturnDate";
            dataGridViewTextBoxColumn8.FillWeight = 28.6631927F;
            dataGridViewTextBoxColumn8.HeaderText = "Returned";
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.ReadOnly = true;
            dataGridViewTextBoxColumn8.Visible = false;
            // 
            // dataGridViewTextBoxColumn9
            // 
            dataGridViewTextBoxColumn9.DataPropertyName = "Status";
            dataGridViewTextBoxColumn9.FillWeight = 20F;
            dataGridViewTextBoxColumn9.HeaderText = "Status";
            dataGridViewTextBoxColumn9.MinimumWidth = 110;
            dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            dataGridViewTextBoxColumn9.ReadOnly = true;
            // 
            // lblEmptyState
            // 
            lblEmptyState.BackColor = Color.White;
            lblEmptyState.Dock = DockStyle.Fill;
            lblEmptyState.ForeColor = Color.FromArgb(125, 85, 96);
            lblEmptyState.Location = new Point(0, 0);
            lblEmptyState.Margin = new Padding(4, 0, 4, 0);
            lblEmptyState.Name = "lblEmptyState";
            lblEmptyState.Size = new Size(865, 594);
            lblEmptyState.TabIndex = 3;
            lblEmptyState.Text = "No active loans right now.";
            lblEmptyState.TextAlign = ContentAlignment.MiddleCenter;
            lblEmptyState.Visible = false;
            // 
            // detailCard
            // 
            detailCard.BorderColor = Color.FromArgb(227, 203, 184);
            detailCard.BorderRadius = 12;
            detailCard.Controls.Add(detailLayout);
            detailCard.CustomizableEdges = customizableEdges5;
            detailCard.Dock = DockStyle.Fill;
            detailCard.FillColor = Color.FromArgb(243, 230, 213);
            detailCard.Location = new Point(931, 0);
            detailCard.Margin = new Padding(0);
            detailCard.Name = "detailCard";
            detailCard.Padding = new Padding(25);
            detailCard.ShadowDecoration.CustomizableEdges = customizableEdges6;
            detailCard.Size = new Size(399, 682);
            detailCard.TabIndex = 1;
            // 
            // detailLayout
            // 
            detailLayout.BackColor = Color.FromArgb(243, 230, 213);
            detailLayout.ColumnCount = 1;
            detailLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            detailLayout.Controls.Add(lblDetailHeading, 0, 0);
            detailLayout.Controls.Add(panelUnselected, 0, 1);
            detailLayout.Controls.Add(panelSelected, 0, 1);
            detailLayout.Controls.Add(lblDueDateCaption, 0, 2);
            detailLayout.Controls.Add(dtpDueDate, 0, 3);
            detailLayout.Controls.Add(btnUpdateDueDate, 0, 6);
            detailLayout.Controls.Add(btnReturn, 0, 7);
            detailLayout.Dock = DockStyle.Fill;
            detailLayout.Location = new Point(25, 25);
            detailLayout.Margin = new Padding(0);
            detailLayout.Name = "detailLayout";
            detailLayout.RowCount = 8;
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            detailLayout.Size = new Size(349, 632);
            detailLayout.TabIndex = 0;
            // 
            // lblDetailHeading
            // 
            lblDetailHeading.Dock = DockStyle.Fill;
            lblDetailHeading.Font = new Font("Georgia", 17F, FontStyle.Bold);
            lblDetailHeading.ForeColor = Color.FromArgb(128, 0, 32);
            lblDetailHeading.Location = new Point(0, 0);
            lblDetailHeading.Margin = new Padding(0);
            lblDetailHeading.Name = "lblDetailHeading";
            lblDetailHeading.Size = new Size(349, 48);
            lblDetailHeading.TabIndex = 0;
            lblDetailHeading.Text = "Selected record";
            lblDetailHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelUnselected
            // 
            panelUnselected.BackColor = Color.FromArgb(243, 230, 213);
            panelUnselected.Controls.Add(lblUnselected);
            panelUnselected.Dock = DockStyle.Fill;
            panelUnselected.Location = new Point(0, 142);
            panelUnselected.Margin = new Padding(0, 2, 0, 12);
            panelUnselected.Name = "panelUnselected";
            panelUnselected.Size = new Size(349, 21);
            panelUnselected.TabIndex = 1;
            // 
            // lblUnselected
            // 
            lblUnselected.Dock = DockStyle.Fill;
            lblUnselected.ForeColor = Color.FromArgb(125, 85, 96);
            lblUnselected.Location = new Point(0, 0);
            lblUnselected.Margin = new Padding(4, 0, 4, 0);
            lblUnselected.Name = "lblUnselected";
            lblUnselected.Padding = new Padding(12);
            lblUnselected.Size = new Size(349, 21);
            lblUnselected.TabIndex = 0;
            lblUnselected.Text = "Pick a record from the list to change its due date or return it.";
            lblUnselected.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelSelected
            // 
            panelSelected.BackColor = Color.FromArgb(243, 230, 213);
            panelSelected.Controls.Add(lblSelectedBorrowed);
            panelSelected.Controls.Add(lblSelectedStudent);
            panelSelected.Controls.Add(lblSelectedTitle);
            panelSelected.Dock = DockStyle.Fill;
            panelSelected.Location = new Point(0, 50);
            panelSelected.Margin = new Padding(0, 2, 0, 8);
            panelSelected.Name = "panelSelected";
            panelSelected.Size = new Size(349, 82);
            panelSelected.TabIndex = 2;
            panelSelected.Visible = false;
            // 
            // lblSelectedBorrowed
            // 
            lblSelectedBorrowed.Dock = DockStyle.Top;
            lblSelectedBorrowed.ForeColor = Color.FromArgb(125, 85, 96);
            lblSelectedBorrowed.Location = new Point(0, 58);
            lblSelectedBorrowed.Margin = new Padding(4, 0, 4, 0);
            lblSelectedBorrowed.Name = "lblSelectedBorrowed";
            lblSelectedBorrowed.Size = new Size(349, 28);
            lblSelectedBorrowed.TabIndex = 0;
            // 
            // lblSelectedStudent
            // 
            lblSelectedStudent.Dock = DockStyle.Top;
            lblSelectedStudent.ForeColor = Color.FromArgb(125, 85, 96);
            lblSelectedStudent.Location = new Point(0, 30);
            lblSelectedStudent.Margin = new Padding(4, 0, 4, 0);
            lblSelectedStudent.Name = "lblSelectedStudent";
            lblSelectedStudent.Size = new Size(349, 28);
            lblSelectedStudent.TabIndex = 1;
            // 
            // lblSelectedTitle
            // 
            lblSelectedTitle.AutoEllipsis = true;
            lblSelectedTitle.Dock = DockStyle.Top;
            lblSelectedTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSelectedTitle.ForeColor = Color.FromArgb(43, 11, 20);
            lblSelectedTitle.Location = new Point(0, 0);
            lblSelectedTitle.Margin = new Padding(4, 0, 4, 0);
            lblSelectedTitle.Name = "lblSelectedTitle";
            lblSelectedTitle.Size = new Size(349, 30);
            lblSelectedTitle.TabIndex = 2;
            // 
            // lblDueDateCaption
            // 
            lblDueDateCaption.Dock = DockStyle.Fill;
            lblDueDateCaption.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            lblDueDateCaption.ForeColor = Color.FromArgb(74, 0, 22);
            lblDueDateCaption.Location = new Point(0, 175);
            lblDueDateCaption.Margin = new Padding(0, 0, 0, 2);
            lblDueDateCaption.Name = "lblDueDateCaption";
            lblDueDateCaption.Size = new Size(349, 53);
            lblDueDateCaption.TabIndex = 3;
            lblDueDateCaption.Text = "Due date";
            lblDueDateCaption.TextAlign = ContentAlignment.BottomLeft;
            // 
            // dtpDueDate
            // 
            dtpDueDate.BackColor = Color.FromArgb(243, 230, 213);
            dtpDueDate.Dock = DockStyle.Fill;
            dtpDueDate.Enabled = false;
            dtpDueDate.Font = new Font("Segoe UI", 10F);
            dtpDueDate.ForeColor = Color.FromArgb(43, 11, 20);
            dtpDueDate.Location = new Point(0, 230);
            dtpDueDate.Margin = new Padding(0, 0, 0, 5);
            dtpDueDate.MinimumSize = new Size(0, 55);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.Size = new Size(349, 55);
            dtpDueDate.TabIndex = 0;
            // 
            // btnUpdateDueDate
            // 
            btnUpdateDueDate.AccessibleRole = AccessibleRole.PushButton;
            btnUpdateDueDate.BackColor = Color.Transparent;
            btnUpdateDueDate.Dock = DockStyle.Fill;
            btnUpdateDueDate.Enabled = false;
            btnUpdateDueDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdateDueDate.ForeColor = Color.White;
            btnUpdateDueDate.Icon = VectorIcon.Calendar;
            btnUpdateDueDate.Location = new Point(0, 517);
            btnUpdateDueDate.Margin = new Padding(0, 5, 0, 8);
            btnUpdateDueDate.MaximumSize = new Size(32767, 52);
            btnUpdateDueDate.Name = "btnUpdateDueDate";
            btnUpdateDueDate.Size = new Size(349, 47);
            btnUpdateDueDate.TabIndex = 1;
            btnUpdateDueDate.Text = "Update due date";
            btnUpdateDueDate.Variant = RoundedButtonVariant.Ghost;
            btnUpdateDueDate.Click += btnUpdateDueDate_Click;
            // 
            // btnReturn
            // 
            btnReturn.AccessibleRole = AccessibleRole.PushButton;
            btnReturn.BackColor = Color.Transparent;
            btnReturn.Dock = DockStyle.Fill;
            btnReturn.Enabled = false;
            btnReturn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnReturn.ForeColor = Color.White;
            btnReturn.Icon = VectorIcon.Check;
            btnReturn.Location = new Point(0, 572);
            btnReturn.Margin = new Padding(0);
            btnReturn.MaximumSize = new Size(32767, 52);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(349, 52);
            btnReturn.TabIndex = 2;
            btnReturn.Text = "Return book";
            btnReturn.Click += btnReturn_Click;
            // 
            // ReturnBooks
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(255, 249, 242);
            ClientSize = new Size(1400, 845);
            Controls.Add(rootLayout);
            Font = new Font("Segoe UI", 10F);
            Margin = new Padding(4);
            MinimumSize = new Size(1170, 763);
            Name = "ReturnBooks";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Returns & due dates";
            rootLayout.ResumeLayout(false);
            headerLayout.ResumeLayout(false);
            bodyLayout.ResumeLayout(false);
            recordsCard.ResumeLayout(false);
            recordsLayout.ResumeLayout(false);
            recordsLayout.PerformLayout();
            recordsViewport.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBorrowRecords).EndInit();
            detailCard.ResumeLayout(false);
            detailLayout.ResumeLayout(false);
            panelUnselected.ResumeLayout(false);
            panelSelected.ResumeLayout(false);
            ResumeLayout(false);
        }

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
    }
}

