namespace Library_Management_System_v0._1.Forms.Loans
{
    partial class MyBorrowedBooksForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            designRoot = new TableLayoutPanel();
            designHeading = new Label();
            designSubtitle = new Label();
            statsLayout = new FlowLayoutPanel();
            statCurrentLoans = new StatPill();
            statDueSoon = new StatPill();
            statOverdue = new StatPill();
            dgvBorrowedBooks = new FlowLayoutPanel();
            loanCardTemplate = new LoanCard();
            emptyState = new EmptyState();
            designRoot.SuspendLayout();
            statsLayout.SuspendLayout();
            dgvBorrowedBooks.SuspendLayout();
            SuspendLayout();
            // 
            // designRoot
            // 
            designRoot.ColumnCount = 1;
            designRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            designRoot.Controls.Add(designHeading, 0, 0);
            designRoot.Controls.Add(designSubtitle, 0, 1);
            designRoot.Controls.Add(statsLayout, 0, 2);
            designRoot.Controls.Add(dgvBorrowedBooks, 0, 3);
            designRoot.Dock = DockStyle.Fill;
            designRoot.Location = new Point(0, 0);
            designRoot.Margin = new Padding(0);
            designRoot.Name = "designRoot";
            designRoot.Padding = new Padding(38, 30, 38, 28);
            designRoot.RowCount = 4;
            designRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            designRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
            designRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            designRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            designRoot.Size = new Size(1300, 875);
            designRoot.TabIndex = 0;
            // 
            // designHeading
            // 
            designHeading.Dock = DockStyle.Fill;
            designHeading.Font = new Font("Georgia", 26F, FontStyle.Bold);
            designHeading.ForeColor = Color.FromArgb(128, 0, 32);
            designHeading.Location = new Point(38, 30);
            designHeading.Margin = new Padding(0);
            designHeading.Name = "designHeading";
            designHeading.Size = new Size(1224, 52);
            designHeading.TabIndex = 0;
            designHeading.Text = "My borrowed books";
            designHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // designSubtitle
            // 
            designSubtitle.Dock = DockStyle.Fill;
            designSubtitle.ForeColor = Color.FromArgb(125, 85, 96);
            designSubtitle.Location = new Point(39, 82);
            designSubtitle.Margin = new Padding(1, 0, 0, 0);
            designSubtitle.Name = "designSubtitle";
            designSubtitle.Size = new Size(1223, 39);
            designSubtitle.TabIndex = 1;
            designSubtitle.Text = "Keep an eye on your due dates so nothing comes back late.";
            designSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // statsLayout
            // 
            statsLayout.Controls.Add(statCurrentLoans);
            statsLayout.Controls.Add(statDueSoon);
            statsLayout.Controls.Add(statOverdue);
            statsLayout.Dock = DockStyle.Fill;
            statsLayout.Location = new Point(38, 126);
            statsLayout.Margin = new Padding(0, 5, 0, 5);
            statsLayout.Name = "statsLayout";
            statsLayout.Size = new Size(1224, 50);
            statsLayout.TabIndex = 2;
            statsLayout.WrapContents = false;
            // 
            // statCurrentLoans
            // 
            statCurrentLoans.BackColor = Color.Transparent;
            statCurrentLoans.Location = new Point(0, 0);
            statCurrentLoans.Margin = new Padding(0, 0, 12, 0);
            statCurrentLoans.Name = "statCurrentLoans";
            statCurrentLoans.Size = new Size(212, 48);
            statCurrentLoans.TabIndex = 0;
            // 
            // statDueSoon
            // 
            statDueSoon.BackColor = Color.Transparent;
            statDueSoon.Caption = "due soon";
            statDueSoon.Location = new Point(224, 0);
            statDueSoon.Margin = new Padding(0, 0, 12, 0);
            statDueSoon.Name = "statDueSoon";
            statDueSoon.Size = new Size(188, 48);
            statDueSoon.TabIndex = 1;
            // 
            // statOverdue
            // 
            statOverdue.BackColor = Color.Transparent;
            statOverdue.Caption = "overdue";
            statOverdue.Location = new Point(424, 0);
            statOverdue.Margin = new Padding(0);
            statOverdue.Name = "statOverdue";
            statOverdue.Size = new Size(175, 48);
            statOverdue.TabIndex = 2;
            // 
            // dgvBorrowedBooks
            // 
            dgvBorrowedBooks.AutoScroll = true;
            dgvBorrowedBooks.BackColor = Color.FromArgb(255, 249, 242);
            dgvBorrowedBooks.Controls.Add(loanCardTemplate);
            dgvBorrowedBooks.Controls.Add(emptyState);
            dgvBorrowedBooks.Dock = DockStyle.Fill;
            dgvBorrowedBooks.FlowDirection = FlowDirection.TopDown;
            dgvBorrowedBooks.Location = new Point(38, 181);
            dgvBorrowedBooks.Margin = new Padding(0);
            dgvBorrowedBooks.Name = "dgvBorrowedBooks";
            dgvBorrowedBooks.Padding = new Padding(2, 2, 10, 2);
            dgvBorrowedBooks.Size = new Size(1224, 591);
            dgvBorrowedBooks.TabIndex = 3;
            dgvBorrowedBooks.WrapContents = false;
            dgvBorrowedBooks.SizeChanged += dgvBorrowedBooks_SizeChanged;
            // 
            // loanCardTemplate
            // 
            loanCardTemplate.BackColor = Color.Transparent;
            loanCardTemplate.BorrowedDate = new DateTime(0L);
            loanCardTemplate.CoverColor = Color.FromArgb(128, 0, 32);
            loanCardTemplate.DueDate = new DateTime(0L);
            loanCardTemplate.Font = new Font("Segoe UI", 10F);
            loanCardTemplate.Location = new Point(2, 2);
            loanCardTemplate.Margin = new Padding(0, 0, 0, 15);
            loanCardTemplate.MinimumSize = new Size(675, 140);
            loanCardTemplate.Name = "loanCardTemplate";
            loanCardTemplate.Size = new Size(1125, 140);
            loanCardTemplate.TabIndex = 0;
            // 
            // emptyState
            // 
            emptyState.BackColor = Color.Transparent;
            emptyState.Location = new Point(2, 157);
            emptyState.Margin = new Padding(0);
            emptyState.Name = "emptyState";
            emptyState.Size = new Size(1125, 212);
            emptyState.TabIndex = 3;
            // 
            // 
            // 
            // MyBorrowedBooksForm
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(255, 249, 242);
            ClientSize = new Size(1300, 875);
            Controls.Add(designRoot);
            Margin = new Padding(4);
            MinimumSize = new Size(1058, 738);
            Name = "MyBorrowedBooksForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "My borrowed books";

            designSubtitle.Font = new Font("Segoe UI", 10F);






            designRoot.ResumeLayout(false);
            statsLayout.ResumeLayout(false);
            dgvBorrowedBooks.ResumeLayout(false);
            ResumeLayout(false);
        }
        #endregion

        private TableLayoutPanel designRoot;
        private Label designHeading;
        private Label designSubtitle;
        private FlowLayoutPanel statsLayout;
        private StatPill statCurrentLoans;
        private StatPill statDueSoon;
        private StatPill statOverdue;
        private FlowLayoutPanel dgvBorrowedBooks;
        private LoanCard loanCardTemplate;
        private EmptyState emptyState;
    }
}

