#nullable enable
namespace Library_Management_System_v0._1.Controls
{
    partial class LeaderboardRankingRow
    {
        private System.ComponentModel.IContainer? components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            rowLayout = new TableLayoutPanel();
            rankPanel = new Guna.UI2.WinForms.Guna2Panel();
            lblRank = new Label();
            bookDetails = new TableLayoutPanel();
            lblBookTitle = new Label();
            lblBookId = new Label();
            lblValue = new Label();
            progressBar = new Guna.UI2.WinForms.Guna2ProgressBar();
            separatorPanel = new Panel();
            rowLayout.SuspendLayout();
            bookDetails.SuspendLayout();
            separatorPanel.SuspendLayout();
            SuspendLayout();
            rowLayout.Name = "rowLayout";
            rowLayout.Dock = DockStyle.Fill;
            rowLayout.Margin = new Padding(0);
            rowLayout.ColumnCount = 3;
            rowLayout.RowCount = 2;
            rowLayout.Padding = new Padding(0, 5, 0, 8);
            rowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 34F));
            rowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize, 0F));
            rowLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rowLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 9F));
            rankPanel.Name = "rankPanel";
            rankPanel.Anchor = AnchorStyles.None;
            rankPanel.Size = new Size(24, 24);
            rankPanel.BorderRadius = 12;
            rankPanel.BorderThickness = 0;
            rankPanel.Controls.Add(lblRank);
            lblRank.Name = "lblRank";
            lblRank.Dock = DockStyle.Fill;
            lblRank.Text = "1";
            lblRank.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRank.ForeColor = Color.White;
            lblRank.BackColor = Color.Transparent;
            lblRank.TextAlign = ContentAlignment.MiddleCenter;
            lblRank.Margin = new Padding(0);
            rankPanel.Margin = new Padding(0, 0, 8, 0);
            rankPanel.FillColor = Color.FromArgb(128, 0, 32);
            rankPanel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rankPanel.TabStop = false;
            rankPanel.AccessibleRole = AccessibleRole.Graphic;
            bookDetails.Name = "bookDetails";
            bookDetails.Dock = DockStyle.Fill;
            bookDetails.Margin = new Padding(0, 0, 6, 2);
            bookDetails.ColumnCount = 1;
            bookDetails.RowCount = 2;
            bookDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bookDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            bookDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            lblBookTitle.Name = "lblBookTitle";
            lblBookTitle.Text = "Book title";
            lblBookTitle.Dock = DockStyle.Fill;
            lblBookTitle.AutoEllipsis = true;
            lblBookTitle.Margin = new Padding(0);
            lblBookTitle.BackColor = Color.Transparent;
            lblBookTitle.ForeColor = Color.FromArgb(43, 11, 20);
            lblBookTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBookTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblBookId.Name = "lblBookId";
            lblBookId.Text = "Book ID";
            lblBookId.Dock = DockStyle.Fill;
            lblBookId.AutoEllipsis = true;
            lblBookId.Margin = new Padding(0);
            lblBookId.BackColor = Color.Transparent;
            lblBookId.ForeColor = Color.FromArgb(125, 85, 96);
            lblBookId.Font = new Font("Segoe UI", 8.5F);
            lblBookId.TextAlign = ContentAlignment.MiddleLeft;
            bookDetails.Controls.Add(lblBookTitle, 0, 0);
            bookDetails.Controls.Add(lblBookId, 0, 1);
            lblValue.Name = "lblValue";
            lblValue.AutoSize = true;
            lblValue.Text = "—";
            lblValue.Dock = DockStyle.Fill;
            lblValue.AutoEllipsis = true;
            lblValue.Margin = new Padding(0);
            lblValue.BackColor = Color.Transparent;
            lblValue.ForeColor = Color.FromArgb(128, 0, 32);
            lblValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblValue.TextAlign = ContentAlignment.MiddleLeft;
            lblValue.TextAlign = ContentAlignment.MiddleRight;
            progressBar.Name = "progressBar";
            progressBar.Dock = DockStyle.Fill;
            progressBar.Margin = new Padding(0, 2, 0, 2);
            progressBar.BorderRadius = 2;
            progressBar.FillColor = Color.FromArgb(227, 203, 184);
            progressBar.ProgressColor = Color.FromArgb(128, 0, 32);
            progressBar.ProgressColor2 = Color.FromArgb(128, 0, 32);
            progressBar.Value = 0;
            progressBar.Maximum = 100;
            progressBar.TabStop = false;
            separatorPanel.Name = "separatorPanel";
            separatorPanel.Dock = DockStyle.Bottom;
            separatorPanel.Height = 1;
            separatorPanel.BackColor = Color.FromArgb(240, 226, 213);
            rowLayout.Controls.Add(rankPanel, 0, 0);
            rowLayout.Controls.Add(bookDetails, 1, 0);
            rowLayout.Controls.Add(lblValue, 2, 0);
            rowLayout.Controls.Add(progressBar, 1, 1);
            rowLayout.SetColumnSpan(progressBar, 2);
            Controls.Add(rowLayout);
            Controls.Add(separatorPanel);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);
            Size = new Size(300, 64);
            MinimumSize = new Size(220, 64);
            Margin = new Padding(0);
            Name = "LeaderboardRankingRow";
            TabStop = false;
            separatorPanel.ResumeLayout(false);
            separatorPanel.PerformLayout();
            bookDetails.ResumeLayout(false);
            bookDetails.PerformLayout();
            rowLayout.ResumeLayout(false);
            rowLayout.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
        private TableLayoutPanel rowLayout = null!;
        private Guna.UI2.WinForms.Guna2Panel rankPanel = null!;
        private Label lblRank = null!;
        private TableLayoutPanel bookDetails = null!;
        private Label lblBookTitle = null!;
        private Label lblBookId = null!;
        private Label lblValue = null!;
        private Guna.UI2.WinForms.Guna2ProgressBar progressBar = null!;
        private Panel separatorPanel = null!;
    }
}

