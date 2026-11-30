namespace Library_Management_System_v0._1.Controls;

partial class StatPill
{
    private Guna.UI2.WinForms.Guna2Panel pill = null!;
    private Label countLabel = null!;
    private Label captionLabel = null!;
    private void InitializeComponent()
    {
        pill = new Guna.UI2.WinForms.Guna2Panel();
        countLabel = new Label();
        captionLabel = new Label();
        SuspendLayout();
        pill.Name = "pill";
        pill.Dock = DockStyle.Fill;
        pill.BorderRadius = 22;
        pill.FillColor = ColorTranslator.FromHtml("#F3E6D5");
        pill.Controls.Add(countLabel);
        pill.Controls.Add(captionLabel);
        countLabel.Name = "countLabel";
        countLabel.Text = "—";
        countLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        countLabel.ForeColor = ThemeTokens.Maroon;
        countLabel.TextAlign = ContentAlignment.MiddleLeft;
        countLabel.Location = new Point(15, 3);
        countLabel.Size = new Size(38, 42);
        captionLabel.Name = "captionLabel";
        captionLabel.Text = "current loans";
        captionLabel.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
        captionLabel.ForeColor = ThemeTokens.Maroon;
        captionLabel.TextAlign = ContentAlignment.MiddleLeft;
        captionLabel.AutoEllipsis = true;
        captionLabel.Location = new Point(54, 3);
        captionLabel.Size = new Size(145, 42);
        captionLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        BackColor = Color.Transparent;
        Size = new Size(212, 48);
        Controls.Add(pill);
        ResumeLayout(false);
    }
}

