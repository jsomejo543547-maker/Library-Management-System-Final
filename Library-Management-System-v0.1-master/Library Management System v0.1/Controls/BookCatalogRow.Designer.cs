#nullable disable
namespace Library_Management_System_v0._1.Controls
{
    partial class BookCatalogRow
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            rowTip = new ToolTip(components);
            surface = new Guna.UI2.WinForms.Guna2Panel();
            rowLayout = new TableLayoutPanel();
            cover = new Guna.UI2.WinForms.Guna2Panel();
            bookIcon = new DashboardIcon();
            details = new TableLayoutPanel();
            lblTitle = new LinkLabel();
            lblAuthor = new Label();
            lblStats = new Label();
            lblCategory = new Label();
            lblAvailability = new Label();
            heartButton = new CatalogHeartButton();
            surface.SuspendLayout();
            rowLayout.SuspendLayout();
            cover.SuspendLayout();
            details.SuspendLayout();
            SuspendLayout();
            // 
            // surface
            // 
            surface.BorderColor = Color.FromArgb(227, 203, 184);
            surface.BorderRadius = 12;
            surface.BorderThickness = 1;
            surface.Controls.Add(rowLayout);
            surface.Cursor = Cursors.Hand;
            surface.CustomizableEdges = customizableEdges5;
            surface.Dock = DockStyle.Fill;
            surface.FillColor = Color.White;
            surface.Location = new Point(0, 0);
            surface.Margin = new Padding(0);
            surface.Name = "surface";
            surface.Padding = new Padding(12);
            surface.ShadowDecoration.CustomizableEdges = customizableEdges6;
            surface.Size = new Size(760, 100);
            surface.TabIndex = 0;
            surface.Click += View_Click;
            // 
            // rowLayout
            // 
            rowLayout.BackColor = Color.Transparent;
            rowLayout.ColumnCount = 5;
            rowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 52F));
            rowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
            rowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
            rowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 32F));
            rowLayout.Controls.Add(cover, 0, 0);
            rowLayout.Controls.Add(details, 1, 0);
            rowLayout.Controls.Add(lblCategory, 2, 0);
            rowLayout.Controls.Add(lblAvailability, 3, 0);
            rowLayout.Controls.Add(heartButton, 4, 0);
            rowLayout.Cursor = Cursors.Hand;
            rowLayout.Dock = DockStyle.Fill;
            rowLayout.Location = new Point(12, 12);
            rowLayout.Margin = new Padding(0);
            rowLayout.Name = "rowLayout";
            rowLayout.RowCount = 1;
            rowLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rowLayout.Size = new Size(736, 76);
            rowLayout.TabIndex = 0;
            rowLayout.Click += View_Click;
            // 
            // cover
            // 
            cover.BorderColor = Color.FromArgb(227, 203, 184);
            cover.BorderRadius = 5;
            cover.BorderThickness = 1;
            cover.Controls.Add(bookIcon);
            cover.Cursor = Cursors.Hand;
            cover.CustomizableEdges = customizableEdges1;
            cover.FillColor = Color.FromArgb(128, 0, 32);
            cover.Location = new Point(0, 0);
            cover.Margin = new Padding(0);
            cover.Name = "cover";
            cover.ShadowDecoration.CustomizableEdges = customizableEdges2;
            cover.Size = new Size(44, 60);
            cover.TabIndex = 0;
            cover.Click += View_Click;
            // 
            // bookIcon
            // 
            bookIcon.BackColor = Color.Transparent;
            bookIcon.Cursor = Cursors.Hand;
            bookIcon.Dock = DockStyle.Fill;
            bookIcon.ForeColor = Color.FromArgb(243, 230, 213);
            bookIcon.Location = new Point(0, 0);
            bookIcon.Margin = new Padding(0);
            bookIcon.Name = "bookIcon";
            bookIcon.Size = new Size(44, 60);
            bookIcon.TabIndex = 0;
            bookIcon.TabStop = false;
            bookIcon.Click += View_Click;
            // 
            // details
            // 
            details.BackColor = Color.Transparent;
            details.ColumnCount = 1;
            details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            details.Controls.Add(lblTitle, 0, 0);
            details.Controls.Add(lblAuthor, 0, 1);
            details.Controls.Add(lblStats, 0, 2);
            details.Cursor = Cursors.Hand;
            details.Dock = DockStyle.Fill;
            details.Location = new Point(52, 0);
            details.Margin = new Padding(0);
            details.Name = "details";
            details.RowCount = 3;
            details.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            details.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            details.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            details.Size = new Size(348, 76);
            details.TabIndex = 1;
            details.Click += View_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoEllipsis = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Cursor = Cursors.Hand;
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(43, 11, 20);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Margin = new Padding(0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(348, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Book title";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.UseMnemonic = false;
            lblTitle.LinkColor = Color.FromArgb(43, 11, 20);
            lblTitle.ActiveLinkColor = Color.FromArgb(128, 0, 32);
            lblTitle.VisitedLinkColor = Color.FromArgb(43, 11, 20);
            lblTitle.LinkBehavior = LinkBehavior.HoverUnderline;
            lblTitle.TabStop = true;
            lblTitle.AccessibleDescription = "Open book details. Press Enter or Space.";
            lblTitle.LinkClicked += View_Click;
            lblTitle.KeyDown += Title_KeyDown;
            // 
            // lblAuthor
            // 
            lblAuthor.AutoEllipsis = true;
            lblAuthor.BackColor = Color.Transparent;
            lblAuthor.Cursor = Cursors.Hand;
            lblAuthor.Dock = DockStyle.Fill;
            lblAuthor.Font = new Font("Segoe UI", 9F);
            lblAuthor.ForeColor = Color.FromArgb(125, 85, 96);
            lblAuthor.Location = new Point(0, 28);
            lblAuthor.Margin = new Padding(0);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(348, 24);
            lblAuthor.TabIndex = 1;
            lblAuthor.Text = "Author · Available copies";
            lblAuthor.TextAlign = ContentAlignment.MiddleLeft;
            lblAuthor.UseMnemonic = false;
            lblAuthor.Click += View_Click;
            // 
            // lblStats
            // 
            lblStats.AutoEllipsis = true;
            lblStats.BackColor = Color.Transparent;
            lblStats.Dock = DockStyle.Fill;
            lblStats.Font = new Font("Segoe UI", 9F);
            lblStats.ForeColor = Color.FromArgb(125, 85, 96);
            lblStats.Location = new Point(0, 52);
            lblStats.Margin = new Padding(0);
            lblStats.Name = "lblStats";
            lblStats.Size = new Size(348, 24);
            lblStats.TabIndex = 2;
            lblStats.Text = "Likes · Views";
            lblStats.TextAlign = ContentAlignment.MiddleLeft;
            lblStats.UseMnemonic = false;
            // 
            // lblCategory
            // 
            lblCategory.AutoEllipsis = true;
            lblCategory.BackColor = Color.Transparent;
            lblCategory.Dock = DockStyle.Fill;
            lblCategory.Font = new Font("Segoe UI", 9F);
            lblCategory.ForeColor = Color.FromArgb(125, 85, 96);
            lblCategory.Location = new Point(400, 0);
            lblCategory.Margin = new Padding(0);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(92, 76);
            lblCategory.TabIndex = 2;
            lblCategory.Text = "Category";
            lblCategory.TextAlign = ContentAlignment.MiddleLeft;
            lblCategory.UseMnemonic = false;
            // 
            // lblAvailability
            // 
            lblAvailability.AutoEllipsis = true;
            lblAvailability.BackColor = Color.Transparent;
            lblAvailability.Dock = DockStyle.Fill;
            lblAvailability.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAvailability.ForeColor = Color.FromArgb(46, 125, 79);
            lblAvailability.Location = new Point(492, 0);
            lblAvailability.Margin = new Padding(0);
            lblAvailability.Name = "lblAvailability";
            lblAvailability.Size = new Size(104, 76);
            lblAvailability.TabIndex = 3;
            lblAvailability.Text = "Available";
            lblAvailability.TextAlign = ContentAlignment.MiddleLeft;
            lblAvailability.UseMnemonic = false;
            // 
            // heartButton
            // 
            heartButton.AccessibleName = "Like this book";
            heartButton.AccessibleRole = AccessibleRole.PushButton;
            heartButton.Anchor = AnchorStyles.None;
            heartButton.BackColor = Color.Transparent;
            heartButton.FlatStyle = FlatStyle.Flat;
            heartButton.ForeColor = Color.FromArgb(128, 0, 32);
            heartButton.Location = new Point(596, 22);
            heartButton.Margin = new Padding(0);
            heartButton.Name = "heartButton";
            heartButton.Size = new Size(32, 32);
            heartButton.TabIndex = 4;
            heartButton.UseVisualStyleBackColor = false;
            heartButton.Click += Heart_Click;
            // 
            // BookCatalogRow
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            BackColor = Color.White;
            Controls.Add(surface);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            Margin = new Padding(0, 0, 0, 10);
            Name = "BookCatalogRow";
            Size = new Size(760, 100);
            surface.ResumeLayout(false);
            rowLayout.ResumeLayout(false);
            cover.ResumeLayout(false);
            details.ResumeLayout(false);
            ResumeLayout(false);
        }
        #endregion
        private ToolTip rowTip;
        private Guna.UI2.WinForms.Guna2Panel surface;
        private TableLayoutPanel rowLayout;
        private Guna.UI2.WinForms.Guna2Panel cover;
        private DashboardIcon bookIcon;
        private TableLayoutPanel details;
        private LinkLabel lblTitle;
        private Label lblAuthor;
        private Label lblStats;
        private Label lblCategory;
        private Label lblAvailability;
        private CatalogHeartButton heartButton;
    }
}

