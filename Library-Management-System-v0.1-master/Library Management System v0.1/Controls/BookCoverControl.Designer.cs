#nullable enable
namespace Library_Management_System_v0._1.Controls
{
    partial class BookCoverControl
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
            cover = new Guna.UI2.WinForms.Guna2Panel();
            spine = new Panel();
            coverLayout = new TableLayoutPanel();
            lblCoverTitle = new Label();
            lblCoverAuthor = new Label();
            cover.SuspendLayout();
            spine.SuspendLayout();
            coverLayout.SuspendLayout();
            SuspendLayout();
            cover.Name = "cover";
            cover.Dock = DockStyle.Fill;
            cover.Margin = new Padding(0);
            cover.FillColor = Color.FromArgb(128, 0, 32);
            cover.BackColor = Color.Transparent;
            cover.BorderRadius = 8;
            cover.BorderThickness = 0;
            cover.BorderColor = Color.FromArgb(227, 203, 184);
            cover.Padding = new Padding(0);
            spine.Name = "spine";
            spine.Dock = DockStyle.Left;
            spine.Width = 7;
            spine.BackColor = Color.FromArgb(89, 0, 22);
            spine.Margin = new Padding(0);
            coverLayout.Name = "coverLayout";
            coverLayout.Dock = DockStyle.Fill;
            coverLayout.Margin = new Padding(0);
            coverLayout.ColumnCount = 1;
            coverLayout.RowCount = 2;
            coverLayout.Padding = new Padding(20, 22, 18, 18);
            coverLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            coverLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            coverLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            lblCoverTitle.Name = "lblCoverTitle";
            lblCoverTitle.Text = "Book title";
            lblCoverTitle.Dock = DockStyle.Fill;
            lblCoverTitle.AutoEllipsis = true;
            lblCoverTitle.Margin = new Padding(0);
            lblCoverTitle.BackColor = Color.Transparent;
            lblCoverTitle.ForeColor = Color.FromArgb(255, 245, 236);
            lblCoverTitle.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
            lblCoverTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblCoverTitle.Font = new Font("Georgia", 23F, FontStyle.Bold);
            lblCoverTitle.TextAlign = ContentAlignment.TopLeft;
            lblCoverAuthor.Name = "lblCoverAuthor";
            lblCoverAuthor.Text = "Author";
            lblCoverAuthor.Dock = DockStyle.Fill;
            lblCoverAuthor.AutoEllipsis = true;
            lblCoverAuthor.Margin = new Padding(0);
            lblCoverAuthor.BackColor = Color.Transparent;
            lblCoverAuthor.ForeColor = Color.FromArgb(243, 230, 213);
            lblCoverAuthor.Font = new Font("Segoe UI", 10F);
            lblCoverAuthor.TextAlign = ContentAlignment.MiddleLeft;
            lblCoverAuthor.TextAlign = ContentAlignment.BottomLeft;
            coverLayout.Controls.Add(lblCoverTitle, 0, 0);
            coverLayout.Controls.Add(lblCoverAuthor, 0, 1);
            cover.Controls.Add(coverLayout);
            Controls.Add(cover);
            cover.Controls.Add(spine);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(255, 249, 242);
            Font = new Font("Segoe UI", 10F);
            Size = new Size(240, 320);
            MinimumSize = new Size(38, 52);
            Name = "BookCoverControl";
            coverLayout.ResumeLayout(false);
            coverLayout.PerformLayout();
            spine.ResumeLayout(false);
            spine.PerformLayout();
            cover.ResumeLayout(false);
            cover.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
        private Guna.UI2.WinForms.Guna2Panel cover = null!;
        private Panel spine = null!;
        private TableLayoutPanel coverLayout = null!;
        private Label lblCoverTitle = null!;
        private Label lblCoverAuthor = null!;
    }
}

