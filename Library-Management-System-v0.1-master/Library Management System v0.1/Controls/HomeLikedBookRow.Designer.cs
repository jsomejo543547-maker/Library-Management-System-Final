#nullable disable
namespace Library_Management_System_v0._1.Controls
{
    partial class HomeLikedBookRow
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            rowTip = new ToolTip(components);
            rowLayout = new TableLayoutPanel();
            cover = new Guna.UI2.WinForms.Guna2Panel();
            coverIcon = new DashboardIcon();
            details = new TableLayoutPanel();
            lblTitle = new Label();
            lblAuthor = new Label();
            heartIcon = new DashboardIcon();
            rowLayout.SuspendLayout();
            cover.SuspendLayout();
            details.SuspendLayout();
            SuspendLayout();
            rowLayout.Name = "rowLayout";
            rowLayout.Dock = DockStyle.Fill;
            rowLayout.Margin = new Padding(0);
            rowLayout.ColumnCount = 3;
            rowLayout.RowCount = 1;
            rowLayout.BackColor = Color.Transparent;
            rowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 38F));
            rowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 24F));
            rowLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rowLayout.Padding = new Padding(0, 4, 0, 4);
            cover.Name = "cover";
            cover.Dock = DockStyle.Fill;
            cover.Height = 46;
            cover.Margin = new Padding(0);
            cover.Padding = new Padding(0);
            cover.BorderRadius = 12;
            cover.BorderThickness = 1;
            cover.BorderColor = Color.FromArgb(227, 203, 184);
            cover.FillColor = Color.FromArgb(64, 86, 104);
            cover.Dock = DockStyle.None;
            cover.Size = new Size(29, 42);
            cover.BorderRadius = 4;
            coverIcon.Name = "coverIcon";
            coverIcon.Icon = VectorIcon.Book;
            coverIcon.ForeColor = Color.FromArgb(243, 230, 213);
            coverIcon.Dock = DockStyle.Fill;
            coverIcon.Margin = new Padding(0);
            cover.Controls.Add(coverIcon);
            rowLayout.Controls.Add(cover, 0, 0);
            details.Name = "details";
            details.Dock = DockStyle.Fill;
            details.Margin = new Padding(0);
            details.ColumnCount = 1;
            details.RowCount = 2;
            details.BackColor = Color.Transparent;
            details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            details.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            details.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Book title";
            lblTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(43, 11, 20);
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Margin = new Padding(0);
            lblTitle.AutoEllipsis = true;
            lblTitle.UseMnemonic = false;
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Text = "Author";
            lblAuthor.Font = new Font("Segoe UI", 9F);
            lblAuthor.ForeColor = Color.FromArgb(125, 85, 96);
            lblAuthor.BackColor = Color.Transparent;
            lblAuthor.Dock = DockStyle.Fill;
            lblAuthor.Margin = new Padding(0);
            lblAuthor.AutoEllipsis = true;
            lblAuthor.UseMnemonic = false;
            lblAuthor.TextAlign = ContentAlignment.MiddleLeft;
            details.Controls.Add(lblTitle, 0, 0);
            details.Controls.Add(lblAuthor, 0, 1);
            rowLayout.Controls.Add(details, 1, 0);
            heartIcon.Name = "heartIcon";
            heartIcon.Icon = VectorIcon.Heart;
            heartIcon.ForeColor = Color.FromArgb(212, 80, 96);
            heartIcon.Dock = DockStyle.Fill;
            heartIcon.Margin = new Padding(0);
            rowLayout.Controls.Add(heartIcon, 2, 0);
            this.Controls.Add(rowLayout);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Inherit;
            DoubleBuffered = true;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);
            Name = "HomeLikedBookRow";
            Size = new Size(300, 54);
            rowLayout.ResumeLayout(true);
            cover.ResumeLayout(true);
            details.ResumeLayout(true);
            ResumeLayout(true);
        }
        #endregion
        private ToolTip rowTip;
        private TableLayoutPanel rowLayout;
        private Guna.UI2.WinForms.Guna2Panel cover;
        private DashboardIcon coverIcon;
        private TableLayoutPanel details;
        private Label lblTitle;
        private Label lblAuthor;
        private DashboardIcon heartIcon;
    }
}

