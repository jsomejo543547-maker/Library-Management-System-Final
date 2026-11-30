namespace Library_Management_System_v0._1.Controls;

partial class LoanCard
{
    private System.ComponentModel.IContainer components = null!;
    private Guna.UI2.WinForms.Guna2Panel cardSurface = null!;
    private Guna.UI2.WinForms.Guna2Panel cover = null!;
    private Label coverSpine = null!;
    private Label bookTitle = null!;
    private Label bookDetails = null!;
    private Guna.UI2.WinForms.Guna2ProgressBar loanProgress = null!;
    private Panel duePanel = null!;
    private Label dueDate = null!;
    private Guna.UI2.WinForms.Guna2Panel statusBadge = null!;
    private Label statusText = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        cardSurface = new Guna.UI2.WinForms.Guna2Panel();
        cover = new Guna.UI2.WinForms.Guna2Panel();
        coverSpine = new Label();
        bookTitle = new Label();
        bookDetails = new Label();
        loanProgress = new Guna.UI2.WinForms.Guna2ProgressBar();
        duePanel = new Panel();
        dueDate = new Label();
        statusBadge = new Guna.UI2.WinForms.Guna2Panel();
        statusText = new Label();
        SuspendLayout();
        cardSurface.Name = "cardSurface";
        cardSurface.Dock = DockStyle.Fill;
        cardSurface.FillColor = Color.White;
        cardSurface.BorderColor = Color.FromArgb(227, 203, 184);
        cardSurface.BorderThickness = 1;
        cardSurface.BorderRadius = 12;
        cardSurface.Padding = new Padding(0, 10, 12, 10);
        cardSurface.Controls.Add(cover);
        cardSurface.Controls.Add(bookTitle);
        cardSurface.Controls.Add(bookDetails);
        cardSurface.Controls.Add(loanProgress);
        cardSurface.Controls.Add(duePanel);
        cardSurface.Controls.SetChildIndex(duePanel, 0);
        cover.Name = "cover";
        cover.Location = new Point(18, 24);
        cover.Size = new Size(46, 62);
        cover.BorderRadius = 7;
        cover.FillColor = ThemeTokens.Maroon;
        cover.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        cover.Controls.Add(coverSpine);
        coverSpine.Name = "coverSpine";
        coverSpine.BackColor = Color.FromArgb(90, 0, 0, 0);
        coverSpine.Location = new Point(0, 0);
        coverSpine.Size = new Size(8, 62);
        bookTitle.Name = "bookTitle";
        bookTitle.Text = "Book title";
        bookTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        bookTitle.ForeColor = ThemeTokens.Ink;
        bookTitle.Location = new Point(82, 18);
        bookTitle.Size = new Size(390, 36);
        bookTitle.AutoEllipsis = true;
        bookTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        bookDetails.Name = "bookDetails";
        bookDetails.Text = "Author · Borrowed date";
        bookDetails.Font = new Font("Segoe UI", 9.5F);
        bookDetails.ForeColor = ThemeTokens.Muted;
        bookDetails.Location = new Point(82, 54);
        bookDetails.Size = new Size(390, 24);
        bookDetails.AutoEllipsis = true;
        bookDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        loanProgress.Name = "loanProgress";
        loanProgress.Location = new Point(82, 82);
        loanProgress.Size = new Size(360, 6);
        loanProgress.BorderRadius = 3;
        loanProgress.FillColor = ThemeTokens.Line;
        loanProgress.ProgressColor = ThemeTokens.Maroon;
        loanProgress.ProgressColor2 = ThemeTokens.Maroon;
        loanProgress.Value = 0;
        duePanel.Name = "duePanel";
        duePanel.Dock = DockStyle.Right;
        duePanel.Width = 180;
        duePanel.BackColor = Color.White;
        duePanel.Controls.Add(dueDate);
        duePanel.Controls.Add(statusBadge);
        dueDate.Name = "dueDate";
        dueDate.Text = "Due date";
        dueDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        dueDate.ForeColor = ThemeTokens.Ink;
        dueDate.TextAlign = ContentAlignment.MiddleRight;
        dueDate.Location = new Point(12, 10);
        dueDate.Size = new Size(150, 26);
        statusBadge.Name = "statusBadge";
        statusBadge.Location = new Point(20, 43);
        statusBadge.Size = new Size(142, 27);
        statusBadge.BorderRadius = 13;
        statusBadge.FillColor = ThemeTokens.Cream;
        statusBadge.Controls.Add(statusText);
        statusText.Name = "statusText";
        statusText.Text = "Due status";
        statusText.BackColor = Color.Transparent;
        statusText.Dock = DockStyle.Fill;
        statusText.TextAlign = ContentAlignment.MiddleCenter;
        statusText.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        statusText.ForeColor = ThemeTokens.Maroon;
        BackColor = Color.Transparent;
        MinimumSize = new Size(675, 112);
        Size = new Size(800, 112);
        Font = new Font("Segoe UI", 10F);
        Controls.Add(cardSurface);
        ResumeLayout(false);
    }
}

