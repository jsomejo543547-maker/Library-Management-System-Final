#nullable disable
using System.ComponentModel;

namespace Library_Management_System_v0._1.Forms.Students
{
    partial class StudentManagementForm
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panelBody = new Guna.UI2.WinForms.Guna2Panel();
            rootLayout = new TableLayoutPanel();
            lblHeading = new Label();
            bodyLayout = new TableLayoutPanel();
            panelForm = new Guna.UI2.WinForms.Guna2Panel();
            formLayout = new TableLayoutPanel();
            lblFormHeading = new Label();
            lblFullName = new Label();
            txtFullName = new RoundedTextBox();
            lblUsername = new Label();
            txtUsername = new RoundedTextBox();
            lblPassword = new Label();
            txtPassword = new RoundedTextBox();
            panelArchive = new FlowLayoutPanel();
            chkArchived = new Guna.UI2.WinForms.Guna2CheckBox();
            btnRestore = new RoundedButton();
            panelRecords = new Guna.UI2.WinForms.Guna2Panel();
            recordsLayout = new TableLayoutPanel();
            panelSearch = new Panel();
            searchLayout = new TableLayoutPanel();
            txtSearch = new RoundedTextBox();
            btnSearch = new RoundedButton();
            dgvStudents = new StudentGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            panelActions = new Panel();
            actionRule = new Panel();
            actionLayout = new TableLayoutPanel();
            flowActionsLeft = new FlowLayoutPanel();
            btnAdd = new RoundedButton();
            btnUpdate = new RoundedButton();
            btnDelete = new RoundedButton();
            btnTogglePassword = new RoundedButton();
            panelBody.SuspendLayout();
            rootLayout.SuspendLayout();
            bodyLayout.SuspendLayout();
            panelForm.SuspendLayout();
            formLayout.SuspendLayout();
            panelArchive.SuspendLayout();
            panelRecords.SuspendLayout();
            recordsLayout.SuspendLayout();
            panelSearch.SuspendLayout();
            searchLayout.SuspendLayout();
            ((ISupportInitialize)dgvStudents).BeginInit();
            panelActions.SuspendLayout();
            actionLayout.SuspendLayout();
            flowActionsLeft.SuspendLayout();
            SuspendLayout();
            // 
            // panelBody
            // 
            panelBody.BorderColor = Color.FromArgb(227, 203, 184);
            panelBody.BorderRadius = 12;
            panelBody.Controls.Add(rootLayout);
            panelBody.CustomizableEdges = customizableEdges5;
            panelBody.Dock = DockStyle.Fill;
            panelBody.FillColor = Color.FromArgb(255, 249, 242);
            panelBody.Location = new Point(0, 0);
            panelBody.Name = "panelBody";
            panelBody.Padding = new Padding(30, 24, 30, 20);
            panelBody.ShadowDecoration.CustomizableEdges = customizableEdges6;
            panelBody.Size = new Size(1180, 676);
            panelBody.TabIndex = 0;
            // 
            // rootLayout
            // 
            rootLayout.ColumnCount = 1;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(lblHeading, 0, 0);
            rootLayout.Controls.Add(bodyLayout, 0, 1);
            rootLayout.Controls.Add(panelActions, 0, 2);
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Location = new Point(30, 24);
            rootLayout.Name = "rootLayout";
            rootLayout.RowCount = 3;
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            rootLayout.Size = new Size(1120, 632);
            rootLayout.TabIndex = 0;
            // 
            // lblHeading
            // 
            lblHeading.Dock = DockStyle.Fill;
            lblHeading.Font = new Font("Georgia", 26F, FontStyle.Bold);
            lblHeading.ForeColor = Color.FromArgb(128, 0, 32);
            lblHeading.Location = new Point(0, 0);
            lblHeading.Margin = new Padding(0);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(1120, 46);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "Student management";
            lblHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // bodyLayout
            // 
            bodyLayout.ColumnCount = 2;
            bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320F));
            bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bodyLayout.Controls.Add(panelForm, 0, 0);
            bodyLayout.Controls.Add(panelRecords, 1, 0);
            bodyLayout.Dock = DockStyle.Fill;
            bodyLayout.Location = new Point(3, 49);
            bodyLayout.Name = "bodyLayout";
            bodyLayout.RowCount = 1;
            bodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            bodyLayout.Size = new Size(1114, 504);
            bodyLayout.TabIndex = 1;
            // 
            // panelForm
            // 
            panelForm.BackColor = Color.Transparent;
            panelForm.BorderColor = Color.FromArgb(227, 203, 184);
            panelForm.BorderRadius = 12;
            panelForm.BorderThickness = 1;
            panelForm.Controls.Add(formLayout);
            panelForm.CustomizableEdges = customizableEdges1;
            panelForm.Dock = DockStyle.Top;
            panelForm.FillColor = Color.FromArgb(243, 230, 213);
            panelForm.Location = new Point(0, 0);
            panelForm.Margin = new Padding(0, 0, 20, 0);
            panelForm.Name = "panelForm";
            panelForm.Padding = new Padding(20);
            panelForm.ShadowDecoration.CustomizableEdges = customizableEdges2;
            panelForm.ShadowDecoration.Depth = 6;
            panelForm.ShadowDecoration.Enabled = true;
            panelForm.Size = new Size(300, 336);
            panelForm.TabIndex = 0;
            // 
            // formLayout
            // 
            formLayout.ColumnCount = 1;
            formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            formLayout.Controls.Add(lblFormHeading, 0, 0);
            formLayout.Controls.Add(lblFullName, 0, 1);
            formLayout.Controls.Add(txtFullName, 0, 2);
            formLayout.Controls.Add(lblUsername, 0, 3);
            formLayout.Controls.Add(txtUsername, 0, 4);
            formLayout.Controls.Add(lblPassword, 0, 5);
            formLayout.Controls.Add(txtPassword, 0, 6);
            formLayout.Controls.Add(panelArchive, 0, 7);
            formLayout.Dock = DockStyle.Fill;
            formLayout.Location = new Point(20, 20);
            formLayout.Name = "formLayout";
            formLayout.RowCount = 8;
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            formLayout.Size = new Size(260, 296);
            formLayout.TabIndex = 0;
            // 
            // lblFormHeading
            // 
            lblFormHeading.Dock = DockStyle.Fill;
            lblFormHeading.Font = new Font("Georgia", 17F, FontStyle.Bold);
            lblFormHeading.ForeColor = Color.FromArgb(128, 0, 32);
            lblFormHeading.Location = new Point(0, 0);
            lblFormHeading.Margin = new Padding(0, 0, 0, 4);
            lblFormHeading.Name = "lblFormHeading";
            lblFormHeading.Size = new Size(260, 32);
            lblFormHeading.TabIndex = 0;
            lblFormHeading.Text = "Account details";
            lblFormHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblFullName
            // 
            lblFullName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblFullName.ForeColor = Color.FromArgb(43, 11, 20);
            lblFullName.Location = new Point(3, 36);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(100, 22);
            lblFullName.TabIndex = 1;
            lblFullName.Text = "Full name";
            lblFullName.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtFullName
            // 
            txtFullName.BackColor = Color.FromArgb(243, 230, 213);
            txtFullName.Dock = DockStyle.Fill;
            txtFullName.Font = new Font("Segoe UI", 10F);
            txtFullName.ForeColor = Color.FromArgb(43, 11, 20);
            txtFullName.Icon = VectorIcon.IdCard;
            txtFullName.IconKind = VectorIcon.IdCard;
            txtFullName.Location = new Point(0, 58);
            txtFullName.Margin = new Padding(0, 0, 0, 6);
            txtFullName.MinimumSize = new Size(0, 44);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Juan Dela Cruz";
            txtFullName.Size = new Size(260, 44);
            txtFullName.TabIndex = 0;
            txtFullName.TabStop = false;
            // 
            // lblUsername
            // 
            lblUsername.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(43, 11, 20);
            lblUsername.Location = new Point(3, 104);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(100, 22);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username";
            lblUsername.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(243, 230, 213);
            txtUsername.Dock = DockStyle.Fill;
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.ForeColor = Color.FromArgb(43, 11, 20);
            txtUsername.Icon = VectorIcon.User;
            txtUsername.IconKind = VectorIcon.User;
            txtUsername.Location = new Point(0, 126);
            txtUsername.Margin = new Padding(0, 0, 0, 6);
            txtUsername.MinimumSize = new Size(0, 44);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "jdelacruz";
            txtUsername.Size = new Size(260, 44);
            txtUsername.TabIndex = 1;
            txtUsername.TabStop = false;
            // 
            // lblPassword
            // 
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(43, 11, 20);
            lblPassword.Location = new Point(3, 172);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(100, 22);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password";
            lblPassword.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(243, 230, 213);
            txtPassword.Dock = DockStyle.Fill;
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.ForeColor = Color.FromArgb(43, 11, 20);
            txtPassword.Icon = VectorIcon.Lock;
            txtPassword.IconKind = VectorIcon.Lock;
            txtPassword.Location = new Point(0, 194);
            txtPassword.Margin = new Padding(0, 0, 0, 6);
            txtPassword.MinimumSize = new Size(0, 44);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Required for new accounts";
            txtPassword.ShowPasswordToggle = true;
            txtPassword.Size = new Size(260, 44);
            txtPassword.TabIndex = 2;
            txtPassword.TabStop = false;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.PasswordToggleClicked += btnTogglePassword_Click;
            // 
            // panelArchive
            // 
            panelArchive.BackColor = Color.Transparent;
            panelArchive.Controls.Add(chkArchived);
            panelArchive.Controls.Add(btnRestore);
            panelArchive.Dock = DockStyle.Fill;
            panelArchive.Location = new Point(3, 243);
            panelArchive.Name = "panelArchive";
            panelArchive.Size = new Size(254, 50);
            panelArchive.TabIndex = 4;
            panelArchive.WrapContents = false;
            // 
            // chkArchived
            // 
            chkArchived.CheckedState.BorderColor = Color.FromArgb(128, 0, 32);
            chkArchived.CheckedState.BorderRadius = 0;
            chkArchived.CheckedState.BorderThickness = 0;
            chkArchived.CheckedState.FillColor = Color.FromArgb(128, 0, 32);
            chkArchived.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            chkArchived.ForeColor = Color.FromArgb(74, 0, 22);
            chkArchived.Location = new Point(0, 2);
            chkArchived.Margin = new Padding(0, 2, 6, 0);
            chkArchived.Name = "chkArchived";
            chkArchived.Size = new Size(132, 36);
            chkArchived.TabIndex = 0;
            chkArchived.Text = "Show archived";
            chkArchived.UncheckedState.BorderColor = Color.FromArgb(128, 0, 32);
            chkArchived.UncheckedState.BorderRadius = 0;
            chkArchived.UncheckedState.BorderThickness = 0;
            chkArchived.UncheckedState.FillColor = Color.White;
            chkArchived.CheckedChanged += chkArchived_CheckedChanged;
            // 
            // btnRestore
            // 
            btnRestore.AccessibleRole = AccessibleRole.PushButton;
            btnRestore.BackColor = Color.Transparent;
            btnRestore.Enabled = false;
            btnRestore.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRestore.ForeColor = Color.White;
            btnRestore.Location = new Point(138, 1);
            btnRestore.Margin = new Padding(0, 1, 0, 0);
            btnRestore.MaximumSize = new Size(32767, 42);
            btnRestore.Name = "btnRestore";
            btnRestore.Size = new Size(90, 36);
            btnRestore.TabIndex = 1;
            btnRestore.Text = "Restore";
            btnRestore.Variant = RoundedButtonVariant.Ghost;
            btnRestore.Click += btnRestore_Click;
            // 
            // panelRecords
            // 
            panelRecords.BackColor = Color.Transparent;
            panelRecords.BorderColor = Color.FromArgb(227, 203, 184);
            panelRecords.BorderRadius = 12;
            panelRecords.BorderThickness = 1;
            panelRecords.Controls.Add(recordsLayout);
            panelRecords.CustomizableEdges = customizableEdges3;
            panelRecords.Dock = DockStyle.Fill;
            panelRecords.FillColor = Color.White;
            panelRecords.Location = new Point(320, 0);
            panelRecords.Margin = new Padding(0);
            panelRecords.Name = "panelRecords";
            panelRecords.Padding = new Padding(12);
            panelRecords.ShadowDecoration.CustomizableEdges = customizableEdges4;
            panelRecords.ShadowDecoration.Depth = 6;
            panelRecords.ShadowDecoration.Enabled = true;
            panelRecords.Size = new Size(794, 504);
            panelRecords.TabIndex = 1;
            // 
            // recordsLayout
            // 
            recordsLayout.ColumnCount = 1;
            recordsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            recordsLayout.Controls.Add(panelSearch, 0, 0);
            recordsLayout.Controls.Add(dgvStudents, 0, 1);
            recordsLayout.Dock = DockStyle.Fill;
            recordsLayout.Location = new Point(12, 12);
            recordsLayout.Name = "recordsLayout";
            recordsLayout.RowCount = 2;
            recordsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            recordsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            recordsLayout.Size = new Size(770, 480);
            recordsLayout.TabIndex = 0;
            // 
            // panelSearch
            // 
            panelSearch.BackColor = Color.Transparent;
            panelSearch.Controls.Add(searchLayout);
            panelSearch.Dock = DockStyle.Fill;
            panelSearch.Location = new Point(3, 3);
            panelSearch.Name = "panelSearch";
            panelSearch.Size = new Size(764, 50);
            panelSearch.TabIndex = 0;
            // 
            // searchLayout
            // 
            searchLayout.ColumnCount = 2;
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 106F));
            searchLayout.Controls.Add(txtSearch, 0, 0);
            searchLayout.Controls.Add(btnSearch, 1, 0);
            searchLayout.Dock = DockStyle.Fill;
            searchLayout.Location = new Point(0, 0);
            searchLayout.Name = "searchLayout";
            searchLayout.RowCount = 1;
            searchLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            searchLayout.Size = new Size(764, 50);
            searchLayout.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = SystemColors.Control;
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.ForeColor = Color.FromArgb(43, 11, 20);
            txtSearch.Icon = VectorIcon.Search;
            txtSearch.IconKind = VectorIcon.Search;
            txtSearch.Location = new Point(0, 3);
            txtSearch.Margin = new Padding(0, 3, 10, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search students";
            txtSearch.Size = new Size(648, 44);
            txtSearch.TabIndex = 3;
            txtSearch.TabStop = false;
            // 
            // btnSearch
            // 
            btnSearch.AccessibleRole = AccessibleRole.PushButton;
            btnSearch.BackColor = Color.Transparent;
            btnSearch.Dock = DockStyle.Fill;
            btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(658, 3);
            btnSearch.Margin = new Padding(0, 3, 0, 3);
            btnSearch.MaximumSize = new Size(32767, 42);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(106, 42);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Search";
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.BackgroundColor = Color.White;
            dgvStudents.BorderStyle = BorderStyle.None;
            dgvStudents.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvStudents.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(243, 230, 213);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(128, 0, 32);
            dataGridViewCellStyle1.Padding = new Padding(12, 0, 5, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(243, 230, 213);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(128, 0, 32);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvStudents.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvStudents.ColumnHeadersHeight = 40;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(43, 11, 20);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(249, 227, 232);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(43, 11, 20);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvStudents.DefaultCellStyle = dataGridViewCellStyle2;
            dgvStudents.Dock = DockStyle.Fill;
            dgvStudents.EnableHeadersVisualStyles = false;
            dgvStudents.GridColor = Color.FromArgb(240, 226, 213);
            dgvStudents.Location = new Point(3, 59);
            dgvStudents.MultiSelect = false;
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.RowHeadersWidth = 51;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(764, 418);
            dgvStudents.TabIndex = 1;
            dgvStudents.CellClick += dgvStudents_CellClick;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.DataPropertyName = "UserID";
            dataGridViewTextBoxColumn1.HeaderText = "User ID";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            dataGridViewTextBoxColumn1.Visible = false;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.DataPropertyName = "FullName";
            dataGridViewTextBoxColumn2.FillWeight = 45F;
            dataGridViewTextBoxColumn2.HeaderText = "Student accounts";
            dataGridViewTextBoxColumn2.MinimumWidth = 180;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.DataPropertyName = "Username";
            dataGridViewTextBoxColumn3.FillWeight = 35F;
            dataGridViewTextBoxColumn3.HeaderText = "Username";
            dataGridViewTextBoxColumn3.MinimumWidth = 130;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.DataPropertyName = "Borrowed";
            dataGridViewTextBoxColumn4.FillWeight = 20F;
            dataGridViewTextBoxColumn4.HeaderText = "Borrowed";
            dataGridViewTextBoxColumn4.MinimumWidth = 90;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.Transparent;
            panelActions.Controls.Add(actionRule);
            panelActions.Controls.Add(actionLayout);
            panelActions.Dock = DockStyle.Fill;
            panelActions.Location = new Point(3, 559);
            panelActions.Name = "panelActions";
            panelActions.Size = new Size(1114, 70);
            panelActions.TabIndex = 2;
            // 
            // actionRule
            // 
            actionRule.BackColor = Color.FromArgb(227, 203, 184);
            actionRule.Dock = DockStyle.Top;
            actionRule.Location = new Point(0, 0);
            actionRule.Name = "actionRule";
            actionRule.Size = new Size(1114, 1);
            actionRule.TabIndex = 0;
            // 
            // actionLayout
            // 
            actionLayout.ColumnCount = 1;
            actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            actionLayout.Controls.Add(flowActionsLeft, 0, 0);
            actionLayout.Dock = DockStyle.Fill;
            actionLayout.Location = new Point(0, 0);
            actionLayout.Name = "actionLayout";
            actionLayout.RowCount = 1;
            actionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            actionLayout.Size = new Size(1114, 70);
            actionLayout.TabIndex = 1;
            // 
            // flowActionsLeft
            // 
            flowActionsLeft.BackColor = Color.Transparent;
            flowActionsLeft.Controls.Add(btnAdd);
            flowActionsLeft.Controls.Add(btnUpdate);
            flowActionsLeft.Controls.Add(btnDelete);
            flowActionsLeft.Dock = DockStyle.Fill;
            flowActionsLeft.Location = new Point(3, 3);
            flowActionsLeft.Name = "flowActionsLeft";
            flowActionsLeft.Padding = new Padding(0, 8, 0, 0);
            flowActionsLeft.Size = new Size(1108, 64);
            flowActionsLeft.TabIndex = 0;
            flowActionsLeft.WrapContents = false;
            // 
            // btnAdd
            // 
            btnAdd.AccessibleRole = AccessibleRole.PushButton;
            btnAdd.BackColor = Color.Transparent;
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(0, 8);
            btnAdd.Margin = new Padding(0, 0, 8, 0);
            btnAdd.MaximumSize = new Size(32767, 42);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(92, 42);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Add";
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.AccessibleRole = AccessibleRole.PushButton;
            btnUpdate.BackColor = Color.Transparent;
            btnUpdate.Enabled = false;
            btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(100, 8);
            btnUpdate.Margin = new Padding(0, 0, 8, 0);
            btnUpdate.MaximumSize = new Size(32767, 42);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(92, 42);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "Update";
            btnUpdate.Variant = RoundedButtonVariant.Ghost;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.AccessibleRole = AccessibleRole.PushButton;
            btnDelete.BackColor = Color.Transparent;
            btnDelete.Enabled = false;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(200, 8);
            btnDelete.Margin = new Padding(0, 0, 8, 0);
            btnDelete.MaximumSize = new Size(32767, 42);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(92, 42);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Archive";
            btnDelete.Variant = RoundedButtonVariant.Danger;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnTogglePassword
            // 
            btnTogglePassword.AccessibleRole = AccessibleRole.PushButton;
            btnTogglePassword.BackColor = Color.Transparent;
            btnTogglePassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTogglePassword.ForeColor = Color.White;
            btnTogglePassword.Icon = VectorIcon.Eye;
            btnTogglePassword.Location = new Point(0, 0);
            btnTogglePassword.Name = "btnTogglePassword";
            btnTogglePassword.Size = new Size(110, 44);
            btnTogglePassword.TabIndex = 0;
            btnTogglePassword.TabStop = false;
            btnTogglePassword.Text = "Show";
            btnTogglePassword.Variant = RoundedButtonVariant.Ghost;
            btnTogglePassword.Visible = false;
            // 
            // StudentManagementForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(255, 249, 242);
            ClientSize = new Size(1180, 676);
            Controls.Add(panelBody);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(899, 638);
            Name = "StudentManagementForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student management";
            panelBody.ResumeLayout(false);
            rootLayout.ResumeLayout(false);
            bodyLayout.ResumeLayout(false);
            panelForm.ResumeLayout(false);
            formLayout.ResumeLayout(false);
            panelArchive.ResumeLayout(false);
            panelRecords.ResumeLayout(false);
            recordsLayout.ResumeLayout(false);
            panelSearch.ResumeLayout(false);
            searchLayout.ResumeLayout(false);
            ((ISupportInitialize)dgvStudents).EndInit();
            panelActions.ResumeLayout(false);
            actionLayout.ResumeLayout(false);
            flowActionsLeft.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void StyleFieldLabel(Label label)
        {
            label.Dock = DockStyle.Fill;
            label.Margin = new Padding(1, 0, 0, 0);
            label.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label.ForeColor = ThemeTokens.MaroonDeep;
            label.TextAlign = ContentAlignment.MiddleLeft;
        }
        #endregion

        private Guna.UI2.WinForms.Guna2Panel panelBody = null!;
        private TableLayoutPanel rootLayout = null!;
        private Label lblHeading = null!;
        private TableLayoutPanel bodyLayout = null!;
        private Guna.UI2.WinForms.Guna2Panel panelForm = null!;
        private TableLayoutPanel formLayout = null!;
        private Label lblFormHeading = null!;
        private Label lblFullName = null!;
        private RoundedTextBox txtFullName = null!;
        private Label lblUsername = null!;
        private RoundedTextBox txtUsername = null!;
        private Label lblPassword = null!;
        private RoundedTextBox txtPassword = null!;
        private FlowLayoutPanel panelArchive = null!;
        private Guna.UI2.WinForms.Guna2CheckBox chkArchived = null!;
        private RoundedButton btnRestore = null!;
        private RoundedButton btnTogglePassword = null!;
        private Guna.UI2.WinForms.Guna2Panel panelRecords = null!;
        private TableLayoutPanel recordsLayout = null!;
        private Panel panelSearch = null!;
        private TableLayoutPanel searchLayout = null!;
        private RoundedTextBox txtSearch = null!;
        private RoundedButton btnSearch = null!;
        private StudentGridView dgvStudents = null!;
        private Panel panelActions = null!;
        private Panel actionRule = null!;
        private TableLayoutPanel actionLayout = null!;
        private FlowLayoutPanel flowActionsLeft = null!;
        private RoundedButton btnAdd = null!;
        private RoundedButton btnUpdate = null!;
        private RoundedButton btnDelete = null!;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
    }
}

