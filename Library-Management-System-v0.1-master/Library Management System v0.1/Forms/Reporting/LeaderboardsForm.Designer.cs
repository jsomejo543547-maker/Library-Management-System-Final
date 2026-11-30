#nullable enable
namespace Library_Management_System_v0._1.Forms.Reporting
{
    partial class LeaderboardsForm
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            designRoot = new TableLayoutPanel();
            headingLayout = new TableLayoutPanel();
            designHeading = new Label();
            lblSubtitle = new Label();
            designBodyHost = new Panel();
            rankingCards = new DashboardWrapPanel();
            pnlMostLiked = new Guna.UI2.WinForms.Guna2Panel();
            layoutMostLiked = new TableLayoutPanel();
            headerMostLiked = new TableLayoutPanel();
            lblMostLiked = new Label();
            metricMostLiked = new Label();
            rankMostLiked1 = new LeaderboardRankingRow();
            rankMostLiked2 = new LeaderboardRankingRow();
            rankMostLiked3 = new LeaderboardRankingRow();
            rankMostLiked4 = new LeaderboardRankingRow();
            rankMostLiked5 = new LeaderboardRankingRow();
            pnlMostBorrowed = new Guna.UI2.WinForms.Guna2Panel();
            layoutMostBorrowed = new TableLayoutPanel();
            headerMostBorrowed = new TableLayoutPanel();
            lblMostBorrowed = new Label();
            metricMostBorrowed = new Label();
            rankMostBorrowed1 = new LeaderboardRankingRow();
            rankMostBorrowed2 = new LeaderboardRankingRow();
            rankMostBorrowed3 = new LeaderboardRankingRow();
            rankMostBorrowed4 = new LeaderboardRankingRow();
            rankMostBorrowed5 = new LeaderboardRankingRow();
            pnlMostViewed = new Guna.UI2.WinForms.Guna2Panel();
            layoutMostViewed = new TableLayoutPanel();
            headerMostViewed = new TableLayoutPanel();
            lblMostViewed = new Label();
            metricMostViewed = new Label();
            rankMostViewed1 = new LeaderboardRankingRow();
            rankMostViewed2 = new LeaderboardRankingRow();
            rankMostViewed3 = new LeaderboardRankingRow();
            rankMostViewed4 = new LeaderboardRankingRow();
            rankMostViewed5 = new LeaderboardRankingRow();
            designRoot.SuspendLayout();
            headingLayout.SuspendLayout();
            designBodyHost.SuspendLayout();
            rankingCards.SuspendLayout();
            pnlMostLiked.SuspendLayout();
            layoutMostLiked.SuspendLayout();
            headerMostLiked.SuspendLayout();
            pnlMostBorrowed.SuspendLayout();
            layoutMostBorrowed.SuspendLayout();
            headerMostBorrowed.SuspendLayout();
            pnlMostViewed.SuspendLayout();
            layoutMostViewed.SuspendLayout();
            headerMostViewed.SuspendLayout();
            SuspendLayout();
            // 
            // designRoot
            // 
            designRoot.ColumnCount = 1;
            designRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            designRoot.Controls.Add(headingLayout, 0, 0);
            designRoot.Controls.Add(designBodyHost, 0, 1);
            designRoot.Dock = DockStyle.Fill;
            designRoot.Location = new Point(0, 0);
            designRoot.Margin = new Padding(0);
            designRoot.Name = "designRoot";
            designRoot.Padding = new Padding(30, 24, 30, 24);
            designRoot.RowCount = 2;
            designRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
            designRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            designRoot.Size = new Size(1160, 660);
            designRoot.TabIndex = 0;
            // 
            // headingLayout
            // 
            headingLayout.ColumnCount = 1;
            headingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headingLayout.Controls.Add(designHeading, 0, 0);
            headingLayout.Controls.Add(lblSubtitle, 0, 1);
            headingLayout.Dock = DockStyle.Fill;
            headingLayout.Location = new Point(30, 24);
            headingLayout.Margin = new Padding(0);
            headingLayout.Name = "headingLayout";
            headingLayout.RowCount = 2;
            headingLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            headingLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            headingLayout.Size = new Size(1100, 82);
            headingLayout.TabIndex = 0;
            // 
            // designHeading
            // 
            designHeading.AutoEllipsis = true;
            designHeading.BackColor = Color.Transparent;
            designHeading.Dock = DockStyle.Fill;
            designHeading.Font = new Font("Georgia", 26F, FontStyle.Bold);
            designHeading.ForeColor = Color.FromArgb(128, 0, 32);
            designHeading.Location = new Point(0, 0);
            designHeading.Margin = new Padding(0);
            designHeading.Name = "designHeading";
            designHeading.Size = new Size(1100, 42);
            designHeading.TabIndex = 0;
            designHeading.Text = "Library leaderboards";
            designHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoEllipsis = true;
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Dock = DockStyle.Fill;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(125, 85, 96);
            lblSubtitle.Location = new Point(0, 42);
            lblSubtitle.Margin = new Padding(0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(1100, 40);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "All-time book likes, borrowing history and views. Archived books are left out.";
            // 
            // designBodyHost
            // 
            designBodyHost.AutoScroll = true;
            designBodyHost.Controls.Add(rankingCards);
            designBodyHost.Dock = DockStyle.Fill;
            designBodyHost.Location = new Point(30, 106);
            designBodyHost.Margin = new Padding(0);
            designBodyHost.Name = "designBodyHost";
            designBodyHost.Size = new Size(1100, 530);
            designBodyHost.TabIndex = 1;
            // 
            // rankingCards
            // 
            rankingCards.AutoSize = true;
            rankingCards.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            rankingCards.Controls.Add(pnlMostLiked);
            rankingCards.Controls.Add(pnlMostBorrowed);
            rankingCards.Controls.Add(pnlMostViewed);
            rankingCards.Dock = DockStyle.Top;
            rankingCards.Location = new Point(0, 0);
            rankingCards.Margin = new Padding(0);
            rankingCards.MaximumColumns = 3;
            rankingCards.MinimumItemWidth = 310;
            rankingCards.Name = "rankingCards";
            rankingCards.Size = new Size(1100, 436);
            rankingCards.TabIndex = 0;
            // 
            // pnlMostLiked
            // 
            pnlMostLiked.BackColor = Color.Transparent;
            pnlMostLiked.BorderColor = Color.FromArgb(227, 203, 184);
            pnlMostLiked.BorderRadius = 12;
            pnlMostLiked.BorderThickness = 1;
            pnlMostLiked.Controls.Add(layoutMostLiked);
            pnlMostLiked.CustomizableEdges = customizableEdges1;
            pnlMostLiked.FillColor = Color.White;
            pnlMostLiked.Location = new Point(0, 0);
            pnlMostLiked.Margin = new Padding(0, 0, 16, 16);
            pnlMostLiked.MinimumSize = new Size(310, 420);
            pnlMostLiked.Name = "pnlMostLiked";
            pnlMostLiked.Padding = new Padding(16, 8, 16, 14);
            pnlMostLiked.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pnlMostLiked.Size = new Size(350, 420);
            pnlMostLiked.TabIndex = 0;
            // 
            // layoutMostLiked
            // 
            layoutMostLiked.ColumnCount = 1;
            layoutMostLiked.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutMostLiked.Controls.Add(headerMostLiked, 0, 0);
            layoutMostLiked.Controls.Add(rankMostLiked1, 0, 1);
            layoutMostLiked.Controls.Add(rankMostLiked2, 0, 2);
            layoutMostLiked.Controls.Add(rankMostLiked3, 0, 3);
            layoutMostLiked.Controls.Add(rankMostLiked4, 0, 4);
            layoutMostLiked.Controls.Add(rankMostLiked5, 0, 5);
            layoutMostLiked.Dock = DockStyle.Fill;
            layoutMostLiked.Location = new Point(16, 8);
            layoutMostLiked.Margin = new Padding(0);
            layoutMostLiked.Name = "layoutMostLiked";
            layoutMostLiked.RowCount = 6;
            layoutMostLiked.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            layoutMostLiked.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutMostLiked.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutMostLiked.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutMostLiked.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutMostLiked.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutMostLiked.Size = new Size(318, 398);
            layoutMostLiked.TabIndex = 0;
            // 
            // headerMostLiked
            // 
            headerMostLiked.ColumnCount = 2;
            headerMostLiked.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerMostLiked.ColumnStyles.Add(new ColumnStyle());
            headerMostLiked.Controls.Add(lblMostLiked, 0, 0);
            headerMostLiked.Controls.Add(metricMostLiked, 1, 0);
            headerMostLiked.Dock = DockStyle.Fill;
            headerMostLiked.Location = new Point(0, 0);
            headerMostLiked.Margin = new Padding(0);
            headerMostLiked.Name = "headerMostLiked";
            headerMostLiked.RowCount = 1;
            headerMostLiked.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            headerMostLiked.Size = new Size(318, 64);
            headerMostLiked.TabIndex = 0;
            // 
            // lblMostLiked
            // 
            lblMostLiked.BackColor = Color.Transparent;
            lblMostLiked.Dock = DockStyle.Fill;
            lblMostLiked.Font = new Font("Georgia", 17F, FontStyle.Bold);
            lblMostLiked.ForeColor = Color.FromArgb(128, 0, 32);
            lblMostLiked.Location = new Point(0, 0);
            lblMostLiked.Margin = new Padding(0);
            lblMostLiked.Name = "lblMostLiked";
            lblMostLiked.Size = new Size(285, 64);
            lblMostLiked.TabIndex = 0;
            lblMostLiked.Text = "Most liked books";
            lblMostLiked.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // metricMostLiked
            // 
            metricMostLiked.AutoEllipsis = true;
            metricMostLiked.AutoSize = true;
            metricMostLiked.BackColor = Color.Transparent;
            metricMostLiked.Dock = DockStyle.Fill;
            metricMostLiked.Font = new Font("Segoe UI", 9F);
            metricMostLiked.ForeColor = Color.FromArgb(125, 85, 96);
            metricMostLiked.Location = new Point(285, 0);
            metricMostLiked.Margin = new Padding(0);
            metricMostLiked.Name = "metricMostLiked";
            metricMostLiked.Size = new Size(33, 64);
            metricMostLiked.TabIndex = 1;
            metricMostLiked.Text = "Likes";
            metricMostLiked.TextAlign = ContentAlignment.MiddleRight;
            // 
            // rankMostLiked1
            // 
            rankMostLiked1.BackColor = Color.White;
            rankMostLiked1.Dock = DockStyle.Fill;
            rankMostLiked1.Font = new Font("Segoe UI", 10F);
            rankMostLiked1.Location = new Point(0, 64);
            rankMostLiked1.Margin = new Padding(0);
            rankMostLiked1.MinimumSize = new Size(275, 80);
            rankMostLiked1.Name = "rankMostLiked1";
            rankMostLiked1.Size = new Size(318, 80);
            rankMostLiked1.TabIndex = 1;
            rankMostLiked1.TabStop = false;
            // 
            // rankMostLiked2
            // 
            rankMostLiked2.BackColor = Color.White;
            rankMostLiked2.Dock = DockStyle.Fill;
            rankMostLiked2.Font = new Font("Segoe UI", 10F);
            rankMostLiked2.Location = new Point(0, 130);
            rankMostLiked2.Margin = new Padding(0);
            rankMostLiked2.MinimumSize = new Size(275, 80);
            rankMostLiked2.Name = "rankMostLiked2";
            rankMostLiked2.Rank = 2;
            rankMostLiked2.Size = new Size(318, 80);
            rankMostLiked2.TabIndex = 2;
            rankMostLiked2.TabStop = false;
            // 
            // rankMostLiked3
            // 
            rankMostLiked3.BackColor = Color.White;
            rankMostLiked3.Dock = DockStyle.Fill;
            rankMostLiked3.Font = new Font("Segoe UI", 10F);
            rankMostLiked3.Location = new Point(0, 196);
            rankMostLiked3.Margin = new Padding(0);
            rankMostLiked3.MinimumSize = new Size(275, 80);
            rankMostLiked3.Name = "rankMostLiked3";
            rankMostLiked3.Rank = 3;
            rankMostLiked3.Size = new Size(318, 80);
            rankMostLiked3.TabIndex = 3;
            rankMostLiked3.TabStop = false;
            // 
            // rankMostLiked4
            // 
            rankMostLiked4.BackColor = Color.White;
            rankMostLiked4.Dock = DockStyle.Fill;
            rankMostLiked4.Font = new Font("Segoe UI", 10F);
            rankMostLiked4.Location = new Point(0, 262);
            rankMostLiked4.Margin = new Padding(0);
            rankMostLiked4.MinimumSize = new Size(275, 80);
            rankMostLiked4.Name = "rankMostLiked4";
            rankMostLiked4.Rank = 4;
            rankMostLiked4.Size = new Size(318, 80);
            rankMostLiked4.TabIndex = 4;
            rankMostLiked4.TabStop = false;
            // 
            // rankMostLiked5
            // 
            rankMostLiked5.BackColor = Color.White;
            rankMostLiked5.Dock = DockStyle.Fill;
            rankMostLiked5.Font = new Font("Segoe UI", 10F);
            rankMostLiked5.Location = new Point(0, 328);
            rankMostLiked5.Margin = new Padding(0);
            rankMostLiked5.MinimumSize = new Size(275, 80);
            rankMostLiked5.Name = "rankMostLiked5";
            rankMostLiked5.Rank = 5;
            rankMostLiked5.Size = new Size(318, 80);
            rankMostLiked5.TabIndex = 5;
            rankMostLiked5.TabStop = false;
            // 
            // pnlMostBorrowed
            // 
            pnlMostBorrowed.BackColor = Color.Transparent;
            pnlMostBorrowed.BorderColor = Color.FromArgb(227, 203, 184);
            pnlMostBorrowed.BorderRadius = 12;
            pnlMostBorrowed.BorderThickness = 1;
            pnlMostBorrowed.Controls.Add(layoutMostBorrowed);
            pnlMostBorrowed.CustomizableEdges = customizableEdges3;
            pnlMostBorrowed.FillColor = Color.White;
            pnlMostBorrowed.Location = new Point(366, 0);
            pnlMostBorrowed.Margin = new Padding(0, 0, 16, 16);
            pnlMostBorrowed.MinimumSize = new Size(310, 420);
            pnlMostBorrowed.Name = "pnlMostBorrowed";
            pnlMostBorrowed.Padding = new Padding(16, 8, 16, 14);
            pnlMostBorrowed.ShadowDecoration.CustomizableEdges = customizableEdges4;
            pnlMostBorrowed.Size = new Size(350, 420);
            pnlMostBorrowed.TabIndex = 1;
            // 
            // layoutMostBorrowed
            // 
            layoutMostBorrowed.ColumnCount = 1;
            layoutMostBorrowed.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutMostBorrowed.Controls.Add(headerMostBorrowed, 0, 0);
            layoutMostBorrowed.Controls.Add(rankMostBorrowed1, 0, 1);
            layoutMostBorrowed.Controls.Add(rankMostBorrowed2, 0, 2);
            layoutMostBorrowed.Controls.Add(rankMostBorrowed3, 0, 3);
            layoutMostBorrowed.Controls.Add(rankMostBorrowed4, 0, 4);
            layoutMostBorrowed.Controls.Add(rankMostBorrowed5, 0, 5);
            layoutMostBorrowed.Dock = DockStyle.Fill;
            layoutMostBorrowed.Location = new Point(16, 8);
            layoutMostBorrowed.Margin = new Padding(0);
            layoutMostBorrowed.Name = "layoutMostBorrowed";
            layoutMostBorrowed.RowCount = 6;
            layoutMostBorrowed.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            layoutMostBorrowed.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutMostBorrowed.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutMostBorrowed.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutMostBorrowed.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutMostBorrowed.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutMostBorrowed.Size = new Size(318, 398);
            layoutMostBorrowed.TabIndex = 0;
            // 
            // headerMostBorrowed
            // 
            headerMostBorrowed.ColumnCount = 2;
            headerMostBorrowed.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerMostBorrowed.ColumnStyles.Add(new ColumnStyle());
            headerMostBorrowed.Controls.Add(lblMostBorrowed, 0, 0);
            headerMostBorrowed.Controls.Add(metricMostBorrowed, 1, 0);
            headerMostBorrowed.Dock = DockStyle.Fill;
            headerMostBorrowed.Location = new Point(0, 0);
            headerMostBorrowed.Margin = new Padding(0);
            headerMostBorrowed.Name = "headerMostBorrowed";
            headerMostBorrowed.RowCount = 1;
            headerMostBorrowed.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            headerMostBorrowed.Size = new Size(318, 64);
            headerMostBorrowed.TabIndex = 0;
            // 
            // lblMostBorrowed
            // 
            lblMostBorrowed.BackColor = Color.Transparent;
            lblMostBorrowed.Dock = DockStyle.Fill;
            lblMostBorrowed.Font = new Font("Georgia", 17F, FontStyle.Bold);
            lblMostBorrowed.ForeColor = Color.FromArgb(128, 0, 32);
            lblMostBorrowed.Location = new Point(0, 0);
            lblMostBorrowed.Margin = new Padding(0);
            lblMostBorrowed.Name = "lblMostBorrowed";
            lblMostBorrowed.Size = new Size(268, 64);
            lblMostBorrowed.TabIndex = 0;
            lblMostBorrowed.Text = "Most borrowed books";
            lblMostBorrowed.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // metricMostBorrowed
            // 
            metricMostBorrowed.AutoEllipsis = true;
            metricMostBorrowed.AutoSize = true;
            metricMostBorrowed.BackColor = Color.Transparent;
            metricMostBorrowed.Dock = DockStyle.Fill;
            metricMostBorrowed.Font = new Font("Segoe UI", 9F);
            metricMostBorrowed.ForeColor = Color.FromArgb(125, 85, 96);
            metricMostBorrowed.Location = new Point(268, 0);
            metricMostBorrowed.Margin = new Padding(0);
            metricMostBorrowed.Name = "metricMostBorrowed";
            metricMostBorrowed.Size = new Size(50, 64);
            metricMostBorrowed.TabIndex = 1;
            metricMostBorrowed.Text = "Borrows";
            metricMostBorrowed.TextAlign = ContentAlignment.MiddleRight;
            // 
            // rankMostBorrowed1
            // 
            rankMostBorrowed1.BackColor = Color.White;
            rankMostBorrowed1.Dock = DockStyle.Fill;
            rankMostBorrowed1.Font = new Font("Segoe UI", 10F);
            rankMostBorrowed1.Location = new Point(0, 64);
            rankMostBorrowed1.Margin = new Padding(0);
            rankMostBorrowed1.MinimumSize = new Size(275, 80);
            rankMostBorrowed1.Name = "rankMostBorrowed1";
            rankMostBorrowed1.Size = new Size(318, 80);
            rankMostBorrowed1.TabIndex = 1;
            rankMostBorrowed1.TabStop = false;
            // 
            // rankMostBorrowed2
            // 
            rankMostBorrowed2.BackColor = Color.White;
            rankMostBorrowed2.Dock = DockStyle.Fill;
            rankMostBorrowed2.Font = new Font("Segoe UI", 10F);
            rankMostBorrowed2.Location = new Point(0, 130);
            rankMostBorrowed2.Margin = new Padding(0);
            rankMostBorrowed2.MinimumSize = new Size(275, 80);
            rankMostBorrowed2.Name = "rankMostBorrowed2";
            rankMostBorrowed2.Rank = 2;
            rankMostBorrowed2.Size = new Size(318, 80);
            rankMostBorrowed2.TabIndex = 2;
            rankMostBorrowed2.TabStop = false;
            // 
            // rankMostBorrowed3
            // 
            rankMostBorrowed3.BackColor = Color.White;
            rankMostBorrowed3.Dock = DockStyle.Fill;
            rankMostBorrowed3.Font = new Font("Segoe UI", 10F);
            rankMostBorrowed3.Location = new Point(0, 196);
            rankMostBorrowed3.Margin = new Padding(0);
            rankMostBorrowed3.MinimumSize = new Size(275, 80);
            rankMostBorrowed3.Name = "rankMostBorrowed3";
            rankMostBorrowed3.Rank = 3;
            rankMostBorrowed3.Size = new Size(318, 80);
            rankMostBorrowed3.TabIndex = 3;
            rankMostBorrowed3.TabStop = false;
            // 
            // rankMostBorrowed4
            // 
            rankMostBorrowed4.BackColor = Color.White;
            rankMostBorrowed4.Dock = DockStyle.Fill;
            rankMostBorrowed4.Font = new Font("Segoe UI", 10F);
            rankMostBorrowed4.Location = new Point(0, 262);
            rankMostBorrowed4.Margin = new Padding(0);
            rankMostBorrowed4.MinimumSize = new Size(275, 80);
            rankMostBorrowed4.Name = "rankMostBorrowed4";
            rankMostBorrowed4.Rank = 4;
            rankMostBorrowed4.Size = new Size(318, 80);
            rankMostBorrowed4.TabIndex = 4;
            rankMostBorrowed4.TabStop = false;
            // 
            // rankMostBorrowed5
            // 
            rankMostBorrowed5.BackColor = Color.White;
            rankMostBorrowed5.Dock = DockStyle.Fill;
            rankMostBorrowed5.Font = new Font("Segoe UI", 10F);
            rankMostBorrowed5.Location = new Point(0, 328);
            rankMostBorrowed5.Margin = new Padding(0);
            rankMostBorrowed5.MinimumSize = new Size(275, 80);
            rankMostBorrowed5.Name = "rankMostBorrowed5";
            rankMostBorrowed5.Rank = 5;
            rankMostBorrowed5.Size = new Size(318, 80);
            rankMostBorrowed5.TabIndex = 5;
            rankMostBorrowed5.TabStop = false;
            // 
            // pnlMostViewed
            // 
            pnlMostViewed.BackColor = Color.Transparent;
            pnlMostViewed.BorderColor = Color.FromArgb(227, 203, 184);
            pnlMostViewed.BorderRadius = 12;
            pnlMostViewed.BorderThickness = 1;
            pnlMostViewed.Controls.Add(layoutMostViewed);
            pnlMostViewed.CustomizableEdges = customizableEdges5;
            pnlMostViewed.FillColor = Color.White;
            pnlMostViewed.Location = new Point(732, 0);
            pnlMostViewed.Margin = new Padding(0, 0, 16, 16);
            pnlMostViewed.MinimumSize = new Size(310, 420);
            pnlMostViewed.Name = "pnlMostViewed";
            pnlMostViewed.Padding = new Padding(16, 8, 16, 14);
            pnlMostViewed.ShadowDecoration.CustomizableEdges = customizableEdges6;
            pnlMostViewed.Size = new Size(350, 420);
            pnlMostViewed.TabIndex = 2;
            // 
            // layoutMostViewed
            // 
            layoutMostViewed.ColumnCount = 1;
            layoutMostViewed.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutMostViewed.Controls.Add(headerMostViewed, 0, 0);
            layoutMostViewed.Controls.Add(rankMostViewed1, 0, 1);
            layoutMostViewed.Controls.Add(rankMostViewed2, 0, 2);
            layoutMostViewed.Controls.Add(rankMostViewed3, 0, 3);
            layoutMostViewed.Controls.Add(rankMostViewed4, 0, 4);
            layoutMostViewed.Controls.Add(rankMostViewed5, 0, 5);
            layoutMostViewed.Dock = DockStyle.Fill;
            layoutMostViewed.Location = new Point(16, 8);
            layoutMostViewed.Margin = new Padding(0);
            layoutMostViewed.Name = "layoutMostViewed";
            layoutMostViewed.RowCount = 6;
            layoutMostViewed.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            layoutMostViewed.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutMostViewed.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutMostViewed.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutMostViewed.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutMostViewed.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutMostViewed.Size = new Size(318, 398);
            layoutMostViewed.TabIndex = 0;
            // 
            // headerMostViewed
            // 
            headerMostViewed.ColumnCount = 2;
            headerMostViewed.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerMostViewed.ColumnStyles.Add(new ColumnStyle());
            headerMostViewed.Controls.Add(lblMostViewed, 0, 0);
            headerMostViewed.Controls.Add(metricMostViewed, 1, 0);
            headerMostViewed.Dock = DockStyle.Fill;
            headerMostViewed.Location = new Point(0, 0);
            headerMostViewed.Margin = new Padding(0);
            headerMostViewed.Name = "headerMostViewed";
            headerMostViewed.RowCount = 1;
            headerMostViewed.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            headerMostViewed.Size = new Size(318, 64);
            headerMostViewed.TabIndex = 0;
            // 
            // lblMostViewed
            // 
            lblMostViewed.BackColor = Color.Transparent;
            lblMostViewed.Dock = DockStyle.Fill;
            lblMostViewed.Font = new Font("Georgia", 17F, FontStyle.Bold);
            lblMostViewed.ForeColor = Color.FromArgb(128, 0, 32);
            lblMostViewed.Location = new Point(0, 0);
            lblMostViewed.Margin = new Padding(0);
            lblMostViewed.Name = "lblMostViewed";
            lblMostViewed.Size = new Size(281, 64);
            lblMostViewed.TabIndex = 0;
            lblMostViewed.Text = "Most viewed books";
            lblMostViewed.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // metricMostViewed
            // 
            metricMostViewed.AutoEllipsis = true;
            metricMostViewed.AutoSize = true;
            metricMostViewed.BackColor = Color.Transparent;
            metricMostViewed.Dock = DockStyle.Fill;
            metricMostViewed.Font = new Font("Segoe UI", 9F);
            metricMostViewed.ForeColor = Color.FromArgb(125, 85, 96);
            metricMostViewed.Location = new Point(281, 0);
            metricMostViewed.Margin = new Padding(0);
            metricMostViewed.Name = "metricMostViewed";
            metricMostViewed.Size = new Size(37, 64);
            metricMostViewed.TabIndex = 1;
            metricMostViewed.Text = "Views";
            metricMostViewed.TextAlign = ContentAlignment.MiddleRight;
            // 
            // rankMostViewed1
            // 
            rankMostViewed1.BackColor = Color.White;
            rankMostViewed1.Dock = DockStyle.Fill;
            rankMostViewed1.Font = new Font("Segoe UI", 10F);
            rankMostViewed1.Location = new Point(0, 64);
            rankMostViewed1.Margin = new Padding(0);
            rankMostViewed1.MinimumSize = new Size(275, 80);
            rankMostViewed1.Name = "rankMostViewed1";
            rankMostViewed1.Size = new Size(318, 80);
            rankMostViewed1.TabIndex = 1;
            rankMostViewed1.TabStop = false;
            // 
            // rankMostViewed2
            // 
            rankMostViewed2.BackColor = Color.White;
            rankMostViewed2.Dock = DockStyle.Fill;
            rankMostViewed2.Font = new Font("Segoe UI", 10F);
            rankMostViewed2.Location = new Point(0, 130);
            rankMostViewed2.Margin = new Padding(0);
            rankMostViewed2.MinimumSize = new Size(275, 80);
            rankMostViewed2.Name = "rankMostViewed2";
            rankMostViewed2.Rank = 2;
            rankMostViewed2.Size = new Size(318, 80);
            rankMostViewed2.TabIndex = 2;
            rankMostViewed2.TabStop = false;
            // 
            // rankMostViewed3
            // 
            rankMostViewed3.BackColor = Color.White;
            rankMostViewed3.Dock = DockStyle.Fill;
            rankMostViewed3.Font = new Font("Segoe UI", 10F);
            rankMostViewed3.Location = new Point(0, 196);
            rankMostViewed3.Margin = new Padding(0);
            rankMostViewed3.MinimumSize = new Size(275, 80);
            rankMostViewed3.Name = "rankMostViewed3";
            rankMostViewed3.Rank = 3;
            rankMostViewed3.Size = new Size(318, 80);
            rankMostViewed3.TabIndex = 3;
            rankMostViewed3.TabStop = false;
            // 
            // rankMostViewed4
            // 
            rankMostViewed4.BackColor = Color.White;
            rankMostViewed4.Dock = DockStyle.Fill;
            rankMostViewed4.Font = new Font("Segoe UI", 10F);
            rankMostViewed4.Location = new Point(0, 262);
            rankMostViewed4.Margin = new Padding(0);
            rankMostViewed4.MinimumSize = new Size(275, 80);
            rankMostViewed4.Name = "rankMostViewed4";
            rankMostViewed4.Rank = 4;
            rankMostViewed4.Size = new Size(318, 80);
            rankMostViewed4.TabIndex = 4;
            rankMostViewed4.TabStop = false;
            // 
            // rankMostViewed5
            // 
            rankMostViewed5.BackColor = Color.White;
            rankMostViewed5.Dock = DockStyle.Fill;
            rankMostViewed5.Font = new Font("Segoe UI", 10F);
            rankMostViewed5.Location = new Point(0, 328);
            rankMostViewed5.Margin = new Padding(0);
            rankMostViewed5.MinimumSize = new Size(275, 80);
            rankMostViewed5.Name = "rankMostViewed5";
            rankMostViewed5.Rank = 5;
            rankMostViewed5.Size = new Size(318, 80);
            rankMostViewed5.TabIndex = 5;
            rankMostViewed5.TabStop = false;
            // 
            // LeaderboardsForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(255, 249, 242);
            ClientSize = new Size(1160, 660);
            Controls.Add(designRoot);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(760, 460);
            Name = "LeaderboardsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Library leaderboards";
            designRoot.ResumeLayout(false);
            headingLayout.ResumeLayout(false);
            designBodyHost.ResumeLayout(false);
            designBodyHost.PerformLayout();
            rankingCards.ResumeLayout(false);
            pnlMostLiked.ResumeLayout(false);
            layoutMostLiked.ResumeLayout(false);
            headerMostLiked.ResumeLayout(false);
            headerMostLiked.PerformLayout();
            pnlMostBorrowed.ResumeLayout(false);
            layoutMostBorrowed.ResumeLayout(false);
            headerMostBorrowed.ResumeLayout(false);
            headerMostBorrowed.PerformLayout();
            pnlMostViewed.ResumeLayout(false);
            layoutMostViewed.ResumeLayout(false);
            headerMostViewed.ResumeLayout(false);
            headerMostViewed.PerformLayout();
            ResumeLayout(false);
        }
        #endregion
        private TableLayoutPanel designRoot = null!;
        private TableLayoutPanel headingLayout = null!;
        private Label designHeading = null!;
        private Label lblSubtitle = null!;
        private Panel designBodyHost = null!;
        private Library_Management_System_v0._1.Controls.DashboardWrapPanel rankingCards = null!;
        private Guna.UI2.WinForms.Guna2Panel pnlMostLiked = null!;
        private TableLayoutPanel layoutMostLiked = null!;
        private TableLayoutPanel headerMostLiked = null!;
        private Label lblMostLiked = null!;
        private Label metricMostLiked = null!;
        private Library_Management_System_v0._1.Controls.LeaderboardRankingRow rankMostLiked1 = null!;
        private Library_Management_System_v0._1.Controls.LeaderboardRankingRow rankMostLiked2 = null!;
        private Library_Management_System_v0._1.Controls.LeaderboardRankingRow rankMostLiked3 = null!;
        private Library_Management_System_v0._1.Controls.LeaderboardRankingRow rankMostLiked4 = null!;
        private Library_Management_System_v0._1.Controls.LeaderboardRankingRow rankMostLiked5 = null!;
        private Guna.UI2.WinForms.Guna2Panel pnlMostBorrowed = null!;
        private TableLayoutPanel layoutMostBorrowed = null!;
        private TableLayoutPanel headerMostBorrowed = null!;
        private Label lblMostBorrowed = null!;
        private Label metricMostBorrowed = null!;
        private Library_Management_System_v0._1.Controls.LeaderboardRankingRow rankMostBorrowed1 = null!;
        private Library_Management_System_v0._1.Controls.LeaderboardRankingRow rankMostBorrowed2 = null!;
        private Library_Management_System_v0._1.Controls.LeaderboardRankingRow rankMostBorrowed3 = null!;
        private Library_Management_System_v0._1.Controls.LeaderboardRankingRow rankMostBorrowed4 = null!;
        private Library_Management_System_v0._1.Controls.LeaderboardRankingRow rankMostBorrowed5 = null!;
        private Guna.UI2.WinForms.Guna2Panel pnlMostViewed = null!;
        private TableLayoutPanel layoutMostViewed = null!;
        private TableLayoutPanel headerMostViewed = null!;
        private Label lblMostViewed = null!;
        private Label metricMostViewed = null!;
        private Library_Management_System_v0._1.Controls.LeaderboardRankingRow rankMostViewed1 = null!;
        private Library_Management_System_v0._1.Controls.LeaderboardRankingRow rankMostViewed2 = null!;
        private Library_Management_System_v0._1.Controls.LeaderboardRankingRow rankMostViewed3 = null!;
        private Library_Management_System_v0._1.Controls.LeaderboardRankingRow rankMostViewed4 = null!;
        private Library_Management_System_v0._1.Controls.LeaderboardRankingRow rankMostViewed5 = null!;
    }
}

