#nullable disable
namespace Library_Management_System_v0._1.Forms.Reporting
{
    partial class ReceiptForm
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel rootLayout;
        private TableLayoutPanel headerLayout;
        private Label designHeading;
        private Label designSubtitle;
        private TableLayoutPanel bodyLayout;
        private Guna.UI2.WinForms.Guna2Panel selectorCard;
        private TableLayoutPanel selectorLayout;
        private Label designLabel1;
        private RoundedComboBox cmbBorrowRecord;
        private RoundedButton btnPrint;
        private RoundedButton btnPreview;
        private Guna.UI2.WinForms.Guna2Panel previewCard;
        private TableLayoutPanel previewLayout;
        private Label previewHeading;
        private TableLayoutPanel previewCanvas;
        private ReceiptPaper receiptPaper;
        private ReceiptPlaceholder receiptPlaceholder;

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
            rootLayout = new TableLayoutPanel();
            headerLayout = new TableLayoutPanel();
            designHeading = new Label();
            designSubtitle = new Label();
            bodyLayout = new TableLayoutPanel();
            selectorCard = new Guna.UI2.WinForms.Guna2Panel();
            selectorLayout = new TableLayoutPanel();
            designLabel1 = new Label();
            btnPrint = new RoundedButton();
            btnPreview = new RoundedButton();
            cmbBorrowRecord = new RoundedComboBox();
            previewCard = new Guna.UI2.WinForms.Guna2Panel();
            previewLayout = new TableLayoutPanel();
            previewHeading = new Label();
            previewCanvas = new TableLayoutPanel();
            receiptPlaceholder = new ReceiptPlaceholder();
            receiptPaper = new ReceiptPaper();
            rootLayout.SuspendLayout();
            headerLayout.SuspendLayout();
            bodyLayout.SuspendLayout();
            selectorCard.SuspendLayout();
            selectorLayout.SuspendLayout();
            previewCard.SuspendLayout();
            previewLayout.SuspendLayout();
            previewCanvas.SuspendLayout();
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
            rootLayout.Padding = new Padding(28, 24, 28, 22);
            rootLayout.RowCount = 2;
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.Size = new Size(1050, 676);
            rootLayout.TabIndex = 0;
            // 
            // headerLayout
            // 
            headerLayout.BackColor = Color.FromArgb(255, 249, 242);
            headerLayout.ColumnCount = 1;
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerLayout.Controls.Add(designHeading, 0, 0);
            headerLayout.Controls.Add(designSubtitle, 0, 1);
            headerLayout.Dock = DockStyle.Fill;
            headerLayout.Location = new Point(28, 24);
            headerLayout.Margin = new Padding(0, 0, 0, 18);
            headerLayout.Name = "headerLayout";
            headerLayout.RowCount = 2;
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            headerLayout.Size = new Size(994, 66);
            headerLayout.TabIndex = 0;
            // 
            // designHeading
            // 
            designHeading.Dock = DockStyle.Fill;
            designHeading.Font = new Font("Georgia", 26F, FontStyle.Bold);
            designHeading.ForeColor = Color.FromArgb(128, 0, 32);
            designHeading.Location = new Point(0, 0);
            designHeading.Margin = new Padding(0);
            designHeading.Name = "designHeading";
            designHeading.Size = new Size(994, 42);
            designHeading.TabIndex = 0;
            designHeading.Text = "Borrowing receipts";
            designHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // designSubtitle
            // 
            designSubtitle.Dock = DockStyle.Fill;
            designSubtitle.Font = new Font("Segoe UI", 10F);
            designSubtitle.ForeColor = Color.FromArgb(125, 85, 96);
            designSubtitle.Location = new Point(2, 42);
            designSubtitle.Margin = new Padding(2, 0, 0, 0);
            designSubtitle.Name = "designSubtitle";
            designSubtitle.Size = new Size(992, 24);
            designSubtitle.TabIndex = 1;
            designSubtitle.Text = "Choose a borrowing record to see its receipt.";
            designSubtitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // bodyLayout
            // 
            bodyLayout.BackColor = Color.FromArgb(255, 249, 242);
            bodyLayout.ColumnCount = 2;
            bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 288F));
            bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bodyLayout.Controls.Add(selectorCard, 0, 0);
            bodyLayout.Controls.Add(previewCard, 1, 0);
            bodyLayout.Dock = DockStyle.Fill;
            bodyLayout.Location = new Point(28, 108);
            bodyLayout.Margin = new Padding(0);
            bodyLayout.Name = "bodyLayout";
            bodyLayout.RowCount = 1;
            bodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            bodyLayout.Size = new Size(994, 546);
            bodyLayout.TabIndex = 1;
            // 
            // selectorCard
            // 
            selectorCard.BorderColor = Color.FromArgb(227, 203, 184);
            selectorCard.BorderRadius = 12;
            selectorCard.BorderThickness = 1;
            selectorCard.Controls.Add(selectorLayout);
            selectorCard.CustomizableEdges = customizableEdges1;
            selectorCard.Dock = DockStyle.Fill;
            selectorCard.FillColor = Color.FromArgb(243, 230, 213);
            selectorCard.Location = new Point(0, 0);
            selectorCard.Margin = new Padding(0, 0, 18, 0);
            selectorCard.Name = "selectorCard";
            selectorCard.Padding = new Padding(20);
            selectorCard.ShadowDecoration.CustomizableEdges = customizableEdges2;
            selectorCard.Size = new Size(270, 546);
            selectorCard.TabIndex = 0;
            // 
            // selectorLayout
            // 
            selectorLayout.BackColor = Color.FromArgb(243, 230, 213);
            selectorLayout.ColumnCount = 1;
            selectorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            selectorLayout.Controls.Add(designLabel1, 0, 0);
            selectorLayout.Controls.Add(btnPrint, 0, 3);
            selectorLayout.Controls.Add(btnPreview, 0, 4);
            selectorLayout.Controls.Add(cmbBorrowRecord, 0, 1);
            selectorLayout.Dock = DockStyle.Fill;
            selectorLayout.Location = new Point(20, 20);
            selectorLayout.Margin = new Padding(0);
            selectorLayout.Name = "selectorLayout";
            selectorLayout.RowCount = 5;
            selectorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            selectorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            selectorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            selectorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            selectorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            selectorLayout.Size = new Size(230, 506);
            selectorLayout.TabIndex = 0;
            // 
            // designLabel1
            // 
            designLabel1.Dock = DockStyle.Fill;
            designLabel1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            designLabel1.ForeColor = Color.FromArgb(74, 0, 22);
            designLabel1.Location = new Point(0, 0);
            designLabel1.Margin = new Padding(0, 0, 0, 2);
            designLabel1.Name = "designLabel1";
            designLabel1.Size = new Size(230, 36);
            designLabel1.TabIndex = 0;
            designLabel1.Text = "Borrowing record";
            designLabel1.TextAlign = ContentAlignment.BottomLeft;
            // 
            // btnPrint
            // 
            btnPrint.AccessibleRole = AccessibleRole.PushButton;
            btnPrint.BackColor = Color.Transparent;
            btnPrint.Dock = DockStyle.Fill;
            btnPrint.Enabled = false;
            btnPrint.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPrint.ForeColor = Color.White;
            btnPrint.Icon = VectorIcon.Printer;
            btnPrint.Location = new Point(0, 410);
            btnPrint.Margin = new Padding(0, 4, 0, 6);
            btnPrint.MaximumSize = new Size(32767, 42);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(230, 40);
            btnPrint.TabIndex = 1;
            btnPrint.Text = "Print receipt";
            btnPrint.Click += btnPrint_Click;
            // 
            // btnPreview
            // 
            btnPreview.AccessibleRole = AccessibleRole.PushButton;
            btnPreview.BackColor = Color.Transparent;
            btnPreview.Dock = DockStyle.Fill;
            btnPreview.Enabled = false;
            btnPreview.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPreview.ForeColor = Color.White;
            btnPreview.Icon = VectorIcon.Eye;
            btnPreview.Location = new Point(0, 456);
            btnPreview.Margin = new Padding(0);
            btnPreview.MaximumSize = new Size(32767, 42);
            btnPreview.Name = "btnPreview";
            btnPreview.Size = new Size(230, 42);
            btnPreview.TabIndex = 2;
            btnPreview.Text = "Print preview";
            btnPreview.Variant = RoundedButtonVariant.Ghost;
            btnPreview.Click += btnPreview_Click;
            // 
            // cmbBorrowRecord
            // 
            cmbBorrowRecord.BackColor = Color.FromArgb(243, 230, 213);
            cmbBorrowRecord.Dock = DockStyle.Fill;
            cmbBorrowRecord.Font = new Font("Segoe UI", 10F);
            cmbBorrowRecord.ForeColor = Color.FromArgb(43, 11, 20);
            cmbBorrowRecord.Icon = VectorIcon.Book;
            cmbBorrowRecord.Location = new Point(0, 38);
            cmbBorrowRecord.Margin = new Padding(0, 0, 0, 4);
            cmbBorrowRecord.MinimumSize = new Size(0, 44);
            cmbBorrowRecord.Name = "cmbBorrowRecord";
            cmbBorrowRecord.Size = new Size(230, 46);
            cmbBorrowRecord.TabIndex = 0;
            cmbBorrowRecord.SelectedIndexChanged += cmbBorrowRecord_SelectedIndexChanged;
            // 
            // previewCard
            // 
            previewCard.BackColor = Color.FromArgb(243, 230, 213);
            previewCard.BorderColor = Color.FromArgb(227, 203, 184);
            previewCard.BorderRadius = 12;
            previewCard.BorderThickness = 1;
            previewCard.Controls.Add(previewLayout);
            previewCard.CustomizableEdges = customizableEdges3;
            previewCard.Dock = DockStyle.Fill;
            previewCard.FillColor = Color.FromArgb(243, 230, 213);
            previewCard.Location = new Point(288, 0);
            previewCard.Margin = new Padding(0);
            previewCard.Name = "previewCard";
            previewCard.Padding = new Padding(18, 14, 18, 16);
            previewCard.ShadowDecoration.CustomizableEdges = customizableEdges4;
            previewCard.Size = new Size(706, 546);
            previewCard.TabIndex = 1;
            // 
            // previewLayout
            // 
            previewLayout.ColumnCount = 1;
            previewLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            previewLayout.Controls.Add(previewHeading, 0, 0);
            previewLayout.Controls.Add(previewCanvas, 0, 1);
            previewLayout.Dock = DockStyle.Fill;
            previewLayout.Location = new Point(18, 14);
            previewLayout.Margin = new Padding(0);
            previewLayout.Name = "previewLayout";
            previewLayout.RowCount = 2;
            previewLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            previewLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            previewLayout.Size = new Size(670, 516);
            previewLayout.TabIndex = 0;
            // 
            // previewHeading
            // 
            previewHeading.BackColor = Color.FromArgb(243, 230, 213);
            previewHeading.Dock = DockStyle.Fill;
            previewHeading.Font = new Font("Georgia", 17F, FontStyle.Bold);
            previewHeading.ForeColor = Color.FromArgb(128, 0, 32);
            previewHeading.Location = new Point(0, 0);
            previewHeading.Margin = new Padding(0, 0, 0, 8);
            previewHeading.Name = "previewHeading";
            previewHeading.Size = new Size(670, 29);
            previewHeading.TabIndex = 1;
            previewHeading.Text = "Receipt preview";
            previewHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // previewCanvas
            // 
            previewCanvas.BackColor = Color.FromArgb(243, 230, 213);
            previewCanvas.ColumnCount = 1;
            previewCanvas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            previewCanvas.Controls.Add(receiptPlaceholder, 0, 0);
            previewCanvas.Controls.Add(receiptPaper, 0, 0);
            previewCanvas.Dock = DockStyle.Fill;
            previewCanvas.Location = new Point(0, 37);
            previewCanvas.Margin = new Padding(0);
            previewCanvas.Name = "previewCanvas";
            previewCanvas.RowCount = 1;
            previewCanvas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            previewCanvas.RowStyles.Add(new RowStyle(SizeType.Absolute, 16F));
            previewCanvas.Size = new Size(670, 479);
            previewCanvas.TabIndex = 0;
            // 
            // receiptPlaceholder
            // 
            receiptPlaceholder.BackColor = Color.Transparent;
            receiptPlaceholder.Dock = DockStyle.Fill;
            receiptPlaceholder.Font = new Font("Segoe UI", 10F);
            receiptPlaceholder.ForeColor = Color.FromArgb(125, 85, 96);
            receiptPlaceholder.Location = new Point(0, 463);
            receiptPlaceholder.Margin = new Padding(0);
            receiptPlaceholder.MinimumSize = new Size(280, 220);
            receiptPlaceholder.Name = "receiptPlaceholder";
            receiptPlaceholder.Size = new Size(670, 220);
            receiptPlaceholder.TabIndex = 1;
            receiptPlaceholder.Text = "The receipt appears here once you select a borrowing record.";
            receiptPlaceholder.Visible = false;
            // 
            // receiptPaper
            // 
            receiptPaper.Anchor = AnchorStyles.None;
            receiptPaper.BackColor = Color.Transparent;
            receiptPaper.Location = new Point(175, 49);
            receiptPaper.Margin = new Padding(0);
            receiptPaper.MaximumSize = new Size(360, 0);
            receiptPaper.MinimumSize = new Size(320, 365);
            receiptPaper.Name = "receiptPaper";
            receiptPaper.Size = new Size(320, 365);
            receiptPaper.TabIndex = 0;
            // 
            // ReceiptForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(255, 249, 242);
            ClientSize = new Size(1050, 676);
            Controls.Add(rootLayout);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(840, 659);
            Name = "ReceiptForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Borrowing receipts";
            rootLayout.ResumeLayout(false);
            headerLayout.ResumeLayout(false);
            bodyLayout.ResumeLayout(false);
            selectorCard.ResumeLayout(false);
            selectorLayout.ResumeLayout(false);
            previewCard.ResumeLayout(false);
            previewLayout.ResumeLayout(false);
            previewCanvas.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}

