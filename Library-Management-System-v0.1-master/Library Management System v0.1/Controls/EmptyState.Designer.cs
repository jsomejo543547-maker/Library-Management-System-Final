namespace Library_Management_System_v0._1.Controls;

partial class EmptyState
{
    private TableLayoutPanel layout = null!;
    private Label titleLabel = null!;
    private Label messageLabel = null!;
    private void InitializeComponent()
    {
        layout = new TableLayoutPanel();
        titleLabel = new Label();
        messageLabel = new Label();
        SuspendLayout();
        layout.Name = "layout";
        layout.Dock = DockStyle.Fill;
        layout.ColumnCount = 1;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowCount = 4;
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
        titleLabel.Name = "titleLabel";
        titleLabel.Text = "No current loans";
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.TextAlign = ContentAlignment.MiddleCenter;
        titleLabel.Font = new Font("Georgia", 17F, FontStyle.Bold);
        titleLabel.ForeColor = ThemeTokens.Maroon;
        messageLabel.Name = "messageLabel";
        messageLabel.Text = "Books you borrow will show up here.";
        messageLabel.Dock = DockStyle.Fill;
        messageLabel.TextAlign = ContentAlignment.MiddleCenter;
        messageLabel.Font = new Font("Segoe UI", 9F);
        messageLabel.ForeColor = ThemeTokens.Muted;
        layout.Controls.Add(titleLabel, 0, 1);
        layout.Controls.Add(messageLabel, 0, 2);
        BackColor = Color.Transparent;
        Size = new Size(480, 170);
        Controls.Add(layout);
        ResumeLayout(false);
    }
}

