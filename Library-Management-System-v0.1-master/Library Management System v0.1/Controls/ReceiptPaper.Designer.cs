#nullable disable
namespace Library_Management_System_v0._1.Controls
{
    partial class ReceiptPaper
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel contentLayout = null!;
        private Label lblLibraryName = null!;
        private Label lblReceiptTitle = null!;
        private ReceiptRule ruleAboveNumber = null!;
        private Label lblReceiptCaption = null!;
        private Label lblReceiptNo = null!;
        private ReceiptRule ruleBelowNumber = null!;
        private Label lblStudentCaption = null!;
        private Label lblStudent = null!;
        private Label lblBookCaption = null!;
        private Label lblBook = null!;
        private Label lblBorrowedCaption = null!;
        private Label lblBorrowed = null!;
        private Guna.UI2.WinForms.Guna2Panel panelDueDate = null!;
        private TableLayoutPanel dueLayout = null!;
        private Label lblDueCaption = null!;
        private Label lblDueDate = null!;
        private ReceiptBarcode barcode = null!;
        private Label lblFooter = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            contentLayout = new TableLayoutPanel();
            lblLibraryName = new Label();
            lblReceiptTitle = new Label();
            ruleAboveNumber = new ReceiptRule();
            lblReceiptCaption = new Label();
            lblReceiptNo = new Label();
            ruleBelowNumber = new ReceiptRule();
            lblStudentCaption = new Label();
            lblStudent = new Label();
            lblBookCaption = new Label();
            lblBook = new Label();
            lblBorrowedCaption = new Label();
            lblBorrowed = new Label();
            panelDueDate = new Guna.UI2.WinForms.Guna2Panel();
            dueLayout = new TableLayoutPanel();
            lblDueCaption = new Label();
            lblDueDate = new Label();
            barcode = new ReceiptBarcode();
            lblFooter = new Label();
            contentLayout.SuspendLayout();
            panelDueDate.SuspendLayout();
            dueLayout.SuspendLayout();
            SuspendLayout();

            contentLayout.Name = "contentLayout";
            contentLayout.Dock = DockStyle.Fill;
            contentLayout.BackColor = Color.Transparent;
            contentLayout.Padding = new Padding(24, 18, 24, 18);
            contentLayout.ColumnCount = 2;
            contentLayout.RowCount = 11;
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblLibraryName.Name = "lblLibraryName";
            lblLibraryName.Text = "Student library";
            lblLibraryName.Font = new Font("Georgia", 15F, FontStyle.Bold);
            lblLibraryName.ForeColor = ThemeTokens.Maroon;
            lblLibraryName.BackColor = Color.Transparent;
            lblLibraryName.Dock = DockStyle.Fill;
            lblLibraryName.TextAlign = ContentAlignment.MiddleLeft;
            contentLayout.Controls.Add(lblLibraryName, 0, 0);
            contentLayout.SetColumnSpan(lblLibraryName, 2);

            lblReceiptTitle.Name = "lblReceiptTitle";
            lblReceiptTitle.Text = "Borrowing receipt";
            lblReceiptTitle.Font = new Font("Segoe UI", 9.75F);
            lblReceiptTitle.ForeColor = ThemeTokens.Muted;
            lblReceiptTitle.BackColor = Color.Transparent;
            lblReceiptTitle.Dock = DockStyle.Fill;
            lblReceiptTitle.TextAlign = ContentAlignment.MiddleLeft;
            contentLayout.Controls.Add(lblReceiptTitle, 0, 1);
            contentLayout.SetColumnSpan(lblReceiptTitle, 2);

            ruleAboveNumber.Name = "ruleAboveNumber";
            ruleAboveNumber.Dock = DockStyle.Fill;
            contentLayout.Controls.Add(ruleAboveNumber, 0, 2);
            contentLayout.SetColumnSpan(ruleAboveNumber, 2);

            lblReceiptCaption.Name = "lblReceiptCaption";
            lblReceiptCaption.Text = "Receipt no.";
            lblReceiptCaption.Font = new Font("Segoe UI", 9.75F);
            lblReceiptCaption.ForeColor = ThemeTokens.Muted;
            lblReceiptCaption.BackColor = Color.Transparent;
            lblReceiptCaption.Dock = DockStyle.Fill;
            lblReceiptCaption.TextAlign = ContentAlignment.MiddleLeft;
            contentLayout.Controls.Add(lblReceiptCaption, 0, 3);
            lblReceiptNo.Name = "lblReceiptNo";
            lblReceiptNo.Text = "";
            lblReceiptNo.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblReceiptNo.ForeColor = ThemeTokens.Ink;
            lblReceiptNo.BackColor = Color.Transparent;
            lblReceiptNo.Dock = DockStyle.Fill;
            lblReceiptNo.TextAlign = ContentAlignment.MiddleRight;
            contentLayout.Controls.Add(lblReceiptNo, 1, 3);

            ruleBelowNumber.Name = "ruleBelowNumber";
            ruleBelowNumber.Dock = DockStyle.Fill;
            contentLayout.Controls.Add(ruleBelowNumber, 0, 4);
            contentLayout.SetColumnSpan(ruleBelowNumber, 2);

            StyleCaption(lblStudentCaption, "Student");
            contentLayout.Controls.Add(lblStudentCaption, 0, 5);
            StyleValue(lblStudent, "");
            contentLayout.Controls.Add(lblStudent, 1, 5);
            StyleCaption(lblBookCaption, "Book");
            contentLayout.Controls.Add(lblBookCaption, 0, 6);
            StyleValue(lblBook, "");
            contentLayout.Controls.Add(lblBook, 1, 6);
            StyleCaption(lblBorrowedCaption, "Borrowed");
            contentLayout.Controls.Add(lblBorrowedCaption, 0, 7);
            StyleValue(lblBorrowed, "");
            contentLayout.Controls.Add(lblBorrowed, 1, 7);

            panelDueDate.Name = "panelDueDate";
            panelDueDate.Dock = DockStyle.Fill;
            panelDueDate.Margin = new Padding(0, 4, 0, 4);
            panelDueDate.BorderRadius = 8;
            panelDueDate.FillColor = ThemeTokens.SelectedRow;
            dueLayout.Name = "dueLayout";
            dueLayout.Dock = DockStyle.Fill;
            dueLayout.BackColor = Color.Transparent;
            dueLayout.ColumnCount = 2;
            dueLayout.RowCount = 1;
            dueLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            dueLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            dueLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblDueCaption.Name = "lblDueCaption";
            lblDueCaption.Text = "Return by";
            lblDueCaption.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblDueCaption.ForeColor = ThemeTokens.Maroon;
            lblDueCaption.BackColor = Color.Transparent;
            lblDueCaption.Dock = DockStyle.Fill;
            lblDueCaption.TextAlign = ContentAlignment.MiddleLeft;
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Text = "";
            lblDueDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDueDate.ForeColor = ThemeTokens.Maroon;
            lblDueDate.BackColor = Color.Transparent;
            lblDueDate.Dock = DockStyle.Fill;
            lblDueDate.TextAlign = ContentAlignment.MiddleRight;
            dueLayout.Controls.Add(lblDueCaption, 0, 0);
            dueLayout.Controls.Add(lblDueDate, 1, 0);
            panelDueDate.Controls.Add(dueLayout);
            contentLayout.Controls.Add(panelDueDate, 0, 8);
            contentLayout.SetColumnSpan(panelDueDate, 2);

            barcode.Name = "barcode";
            barcode.Dock = DockStyle.Fill;
            barcode.Margin = new Padding(4, 4, 4, 2);
            contentLayout.Controls.Add(barcode, 0, 9);
            contentLayout.SetColumnSpan(barcode, 2);

            lblFooter.Name = "lblFooter";
            lblFooter.Text = "Please return the book on or before the due date.";
            lblFooter.Font = new Font("Segoe UI", 9F);
            lblFooter.ForeColor = ThemeTokens.Muted;
            lblFooter.BackColor = Color.Transparent;
            lblFooter.Dock = DockStyle.Fill;
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            contentLayout.Controls.Add(lblFooter, 0, 10);
            contentLayout.SetColumnSpan(lblFooter, 2);

            Controls.Add(contentLayout);
            AutoScaleMode = AutoScaleMode.Dpi;
            Name = "ReceiptPaper";
            Size = new Size(360, 390);
            contentLayout.ResumeLayout(false);
            panelDueDate.ResumeLayout(false);
            dueLayout.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void StyleCaption(Label label, string text)
        {
            label.Name = "lbl" + text;
            label.Text = text;
            label.Font = new Font("Segoe UI", 9.5F);
            label.ForeColor = ThemeTokens.Muted;
            label.BackColor = Color.Transparent;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
        }

        private static void StyleValue(Label label, string text)
        {
            label.Text = text;
            label.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label.ForeColor = ThemeTokens.Ink;
            label.BackColor = Color.Transparent;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleRight;
            label.AutoEllipsis = true;
        }
    }
}

