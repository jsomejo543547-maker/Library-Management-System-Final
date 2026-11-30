#nullable disable
namespace Library_Management_System_v0._1.Forms.Books
{
    partial class UnavailableBooksForm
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UnavailableBooksForm));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            designRoot = new TableLayoutPanel();
            headingLayout = new TableLayoutPanel();
            designHeading = new Label();
            lblSubtitle = new Label();
            searchLayout = new TableLayoutPanel();
            txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            lblRemovedCount = new Label();
            recordsCard = new Guna.UI2.WinForms.Guna2Panel();
            recordsLayout = new TableLayoutPanel();
            catalogHeader = new TableLayoutPanel();
            lblCatalogHeader = new Label();
            lblCategoryHeader = new Label();
            lblRemovedHeader = new Label();
            recordsViewport = new Panel();
            recordsList = new Panel();
            designRowTemplate = new ArchivedBookRow();
            emptyState = new TableLayoutPanel();
            lblEmptyTitle = new Label();
            lblEmptyMessage = new Label();
            designActions = new TableLayoutPanel();
            restoreActions = new TableLayoutPanel();
            btnRestore = new Guna.UI2.WinForms.Guna2Button();
            lblSelectionHint = new Label();
            actionSeparator = new Panel();
            designRoot.SuspendLayout();
            headingLayout.SuspendLayout();
            searchLayout.SuspendLayout();
            recordsCard.SuspendLayout();
            recordsLayout.SuspendLayout();
            catalogHeader.SuspendLayout();
            recordsViewport.SuspendLayout();
            recordsList.SuspendLayout();
            emptyState.SuspendLayout();
            designActions.SuspendLayout();
            restoreActions.SuspendLayout();
            SuspendLayout();
            // 
            // designRoot
            // 
            designRoot.ColumnCount = 1;
            designRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            designRoot.Controls.Add(headingLayout, 0, 0);
            designRoot.Controls.Add(searchLayout, 0, 1);
            designRoot.Controls.Add(recordsCard, 0, 2);
            designRoot.Controls.Add(designActions, 0, 3);
            designRoot.Dock = DockStyle.Fill;
            designRoot.Location = new Point(0, 0);
            designRoot.Margin = new Padding(0);
            designRoot.Name = "designRoot";
            designRoot.Padding = new Padding(30, 24, 30, 24);
            designRoot.RowCount = 4;
            designRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
            designRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            designRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            designRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
            designRoot.Size = new Size(1000, 650);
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
            headingLayout.Size = new Size(940, 82);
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
            designHeading.Size = new Size(940, 42);
            designHeading.TabIndex = 0;
            designHeading.Text = "Removed books";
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
            lblSubtitle.Size = new Size(940, 40);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Restored books return to the main catalog.";
            // 
            // searchLayout
            // 
            searchLayout.ColumnCount = 2;
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 436F));
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            searchLayout.Controls.Add(txtSearch, 0, 0);
            searchLayout.Controls.Add(lblRemovedCount, 1, 0);
            searchLayout.Dock = DockStyle.Fill;
            searchLayout.Location = new Point(30, 106);
            searchLayout.Margin = new Padding(0);
            searchLayout.Name = "searchLayout";
            searchLayout.Padding = new Padding(0, 0, 0, 16);
            searchLayout.RowCount = 1;
            searchLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            searchLayout.Size = new Size(940, 62);
            searchLayout.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.AccessibleName = "Search removed books";
            txtSearch.BorderColor = Color.FromArgb(227, 203, 184);
            txtSearch.BorderRadius = 9;
            txtSearch.CustomizableEdges = customizableEdges1;
            txtSearch.DefaultText = "";
            txtSearch.DisabledState.BorderColor = Color.FromArgb(227, 203, 184);
            txtSearch.DisabledState.FillColor = Color.FromArgb(243, 230, 213);
            txtSearch.DisabledState.ForeColor = Color.FromArgb(125, 85, 96);
            txtSearch.DisabledState.PlaceholderForeColor = Color.FromArgb(125, 85, 96);
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.FocusedState.BorderColor = Color.FromArgb(128, 0, 32);
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.ForeColor = Color.FromArgb(43, 11, 20);
            txtSearch.HoverState.BorderColor = Color.FromArgb(211, 178, 156);
            txtSearch.IconLeft = (Image)resources.GetObject("txtSearch.IconLeft");
            txtSearch.IconLeftOffset = new Point(10, 0);
            txtSearch.Location = new Point(0, 0);
            txtSearch.Margin = new Padding(0);
            txtSearch.MaximumSize = new Size(420, 46);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderForeColor = Color.FromArgb(125, 85, 96);
            txtSearch.PlaceholderText = "Search removed books";
            txtSearch.SelectedText = "";
            txtSearch.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtSearch.Size = new Size(420, 46);
            txtSearch.TabIndex = 0;
            txtSearch.TextOffset = new Point(8, 0);
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblRemovedCount
            // 
            lblRemovedCount.AutoEllipsis = true;
            lblRemovedCount.BackColor = Color.Transparent;
            lblRemovedCount.Dock = DockStyle.Fill;
            lblRemovedCount.Font = new Font("Segoe UI", 10F);
            lblRemovedCount.ForeColor = Color.FromArgb(125, 85, 96);
            lblRemovedCount.Location = new Point(452, 0);
            lblRemovedCount.Margin = new Padding(16, 0, 0, 0);
            lblRemovedCount.Name = "lblRemovedCount";
            lblRemovedCount.Size = new Size(488, 46);
            lblRemovedCount.TabIndex = 1;
            lblRemovedCount.Text = "Removed books";
            lblRemovedCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // recordsCard
            // 
            recordsCard.BackColor = Color.Transparent;
            recordsCard.BorderColor = Color.FromArgb(227, 203, 184);
            recordsCard.BorderRadius = 12;
            recordsCard.BorderThickness = 1;
            recordsCard.Controls.Add(recordsLayout);
            recordsCard.CustomizableEdges = customizableEdges3;
            recordsCard.Dock = DockStyle.Fill;
            recordsCard.FillColor = Color.White;
            recordsCard.Location = new Point(30, 168);
            recordsCard.Margin = new Padding(0, 0, 0, 16);
            recordsCard.Name = "recordsCard";
            recordsCard.Padding = new Padding(1);
            recordsCard.ShadowDecoration.CustomizableEdges = customizableEdges4;
            recordsCard.Size = new Size(940, 364);
            recordsCard.TabIndex = 2;
            // 
            // recordsLayout
            // 
            recordsLayout.ColumnCount = 1;
            recordsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            recordsLayout.Controls.Add(catalogHeader, 0, 0);
            recordsLayout.Controls.Add(recordsViewport, 0, 1);
            recordsLayout.Dock = DockStyle.Fill;
            recordsLayout.Location = new Point(1, 1);
            recordsLayout.Margin = new Padding(0);
            recordsLayout.Name = "recordsLayout";
            recordsLayout.Padding = new Padding(0, 6, 0, 6);
            recordsLayout.RowCount = 2;
            recordsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            recordsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            recordsLayout.Size = new Size(938, 362);
            recordsLayout.TabIndex = 0;
            // 
            // catalogHeader
            // 
            catalogHeader.BackColor = Color.FromArgb(243, 230, 213);
            catalogHeader.ColumnCount = 4;
            catalogHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));
            catalogHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            catalogHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            catalogHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            catalogHeader.Controls.Add(lblCatalogHeader, 1, 0);
            catalogHeader.Controls.Add(lblCategoryHeader, 2, 0);
            catalogHeader.Controls.Add(lblRemovedHeader, 3, 0);
            catalogHeader.Dock = DockStyle.Fill;
            catalogHeader.Location = new Point(0, 6);
            catalogHeader.Margin = new Padding(0);
            catalogHeader.Name = "catalogHeader";
            catalogHeader.Padding = new Padding(16, 0, 36, 0);
            catalogHeader.RowCount = 1;
            catalogHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            catalogHeader.Size = new Size(938, 44);
            catalogHeader.TabIndex = 0;
            // 
            // lblCatalogHeader
            // 
            lblCatalogHeader.AutoEllipsis = true;
            lblCatalogHeader.BackColor = Color.Transparent;
            lblCatalogHeader.Dock = DockStyle.Fill;
            lblCatalogHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCatalogHeader.ForeColor = Color.FromArgb(125, 85, 96);
            lblCatalogHeader.Location = new Point(60, 0);
            lblCatalogHeader.Margin = new Padding(0);
            lblCatalogHeader.Name = "lblCatalogHeader";
            lblCatalogHeader.Size = new Size(488, 44);
            lblCatalogHeader.TabIndex = 0;
            lblCatalogHeader.Text = "Removed book catalog";
            lblCatalogHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCategoryHeader
            // 
            lblCategoryHeader.AutoEllipsis = true;
            lblCategoryHeader.BackColor = Color.Transparent;
            lblCategoryHeader.Dock = DockStyle.Fill;
            lblCategoryHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCategoryHeader.ForeColor = Color.FromArgb(125, 85, 96);
            lblCategoryHeader.Location = new Point(548, 0);
            lblCategoryHeader.Margin = new Padding(0);
            lblCategoryHeader.Name = "lblCategoryHeader";
            lblCategoryHeader.Size = new Size(185, 44);
            lblCategoryHeader.TabIndex = 1;
            lblCategoryHeader.Text = "Category";
            lblCategoryHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRemovedHeader
            // 
            lblRemovedHeader.AutoEllipsis = true;
            lblRemovedHeader.BackColor = Color.Transparent;
            lblRemovedHeader.Dock = DockStyle.Fill;
            lblRemovedHeader.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRemovedHeader.ForeColor = Color.FromArgb(125, 85, 96);
            lblRemovedHeader.Location = new Point(733, 0);
            lblRemovedHeader.Margin = new Padding(0);
            lblRemovedHeader.Name = "lblRemovedHeader";
            lblRemovedHeader.Size = new Size(169, 44);
            lblRemovedHeader.TabIndex = 2;
            lblRemovedHeader.Text = "Removed on";
            lblRemovedHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // recordsViewport
            // 
            recordsViewport.BackColor = Color.White;
            recordsViewport.Controls.Add(recordsList);
            recordsViewport.Controls.Add(emptyState);
            recordsViewport.Dock = DockStyle.Fill;
            recordsViewport.Location = new Point(0, 50);
            recordsViewport.Margin = new Padding(0);
            recordsViewport.Name = "recordsViewport";
            recordsViewport.Size = new Size(938, 306);
            recordsViewport.TabIndex = 1;
            // 
            // recordsList
            // 
            recordsList.AutoScroll = true;
            recordsList.BackColor = Color.White;
            recordsList.Controls.Add(designRowTemplate);
            recordsList.Dock = DockStyle.Fill;
            recordsList.Location = new Point(0, 0);
            recordsList.Margin = new Padding(0);
            recordsList.Name = "recordsList";
            recordsList.Padding = new Padding(0, 0, 20, 0);
            recordsList.Size = new Size(938, 306);
            recordsList.TabIndex = 0;
            // 
            // designRowTemplate
            // 
            designRowTemplate.BackColor = Color.White;
            designRowTemplate.Dock = DockStyle.Top;
            designRowTemplate.Font = new Font("Segoe UI", 10F);
            designRowTemplate.Location = new Point(0, 0);
            designRowTemplate.Margin = new Padding(0);
            designRowTemplate.MinimumSize = new Size(600, 82);
            designRowTemplate.Name = "designRowTemplate";
            designRowTemplate.Size = new Size(918, 82);
            designRowTemplate.TabIndex = 0;
            designRowTemplate.TabStop = false;
            // 
            // emptyState
            // 
            emptyState.BackColor = Color.White;
            emptyState.ColumnCount = 1;
            emptyState.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            emptyState.Controls.Add(lblEmptyTitle, 0, 1);
            emptyState.Controls.Add(lblEmptyMessage, 0, 2);
            emptyState.Dock = DockStyle.Fill;
            emptyState.Location = new Point(0, 0);
            emptyState.Margin = new Padding(0);
            emptyState.Name = "emptyState";
            emptyState.Padding = new Padding(20);
            emptyState.RowCount = 4;
            emptyState.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            emptyState.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            emptyState.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            emptyState.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            emptyState.Size = new Size(938, 306);
            emptyState.TabIndex = 1;
            emptyState.Visible = false;
            // 
            // lblEmptyTitle
            // 
            lblEmptyTitle.AutoEllipsis = true;
            lblEmptyTitle.BackColor = Color.Transparent;
            lblEmptyTitle.Dock = DockStyle.Fill;
            lblEmptyTitle.Font = new Font("Georgia", 17F, FontStyle.Bold);
            lblEmptyTitle.ForeColor = Color.FromArgb(128, 0, 32);
            lblEmptyTitle.Location = new Point(20, 112);
            lblEmptyTitle.Margin = new Padding(0);
            lblEmptyTitle.Name = "lblEmptyTitle";
            lblEmptyTitle.Size = new Size(898, 32);
            lblEmptyTitle.TabIndex = 0;
            lblEmptyTitle.Text = "Nothing removed";
            lblEmptyTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblEmptyMessage
            // 
            lblEmptyMessage.AutoEllipsis = true;
            lblEmptyMessage.BackColor = Color.Transparent;
            lblEmptyMessage.Dock = DockStyle.Fill;
            lblEmptyMessage.Font = new Font("Segoe UI", 10F);
            lblEmptyMessage.ForeColor = Color.FromArgb(125, 85, 96);
            lblEmptyMessage.Location = new Point(20, 144);
            lblEmptyMessage.Margin = new Padding(0);
            lblEmptyMessage.Name = "lblEmptyMessage";
            lblEmptyMessage.Size = new Size(898, 50);
            lblEmptyMessage.TabIndex = 1;
            lblEmptyMessage.Text = "Books you remove from the catalog will appear here.";
            lblEmptyMessage.TextAlign = ContentAlignment.TopCenter;
            // 
            // designActions
            // 
            designActions.ColumnCount = 1;
            designActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            designActions.Controls.Add(restoreActions, 0, 1);
            designActions.Controls.Add(actionSeparator, 0, 0);
            designActions.Dock = DockStyle.Fill;
            designActions.Location = new Point(30, 548);
            designActions.Margin = new Padding(0);
            designActions.Name = "designActions";
            designActions.RowCount = 2;
            designActions.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            designActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            designActions.Size = new Size(940, 78);
            designActions.TabIndex = 3;
            // 
            // restoreActions
            // 
            restoreActions.ColumnCount = 2;
            restoreActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 148F));
            restoreActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            restoreActions.Controls.Add(btnRestore, 0, 0);
            restoreActions.Controls.Add(lblSelectionHint, 1, 0);
            restoreActions.Dock = DockStyle.Fill;
            restoreActions.Location = new Point(0, 1);
            restoreActions.Margin = new Padding(0);
            restoreActions.Name = "restoreActions";
            restoreActions.RowCount = 1;
            restoreActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            restoreActions.Size = new Size(940, 77);
            restoreActions.TabIndex = 1;
            // 
            // btnRestore
            // 
            btnRestore.BorderColor = Color.FromArgb(128, 0, 32);
            btnRestore.BorderRadius = 10;
            btnRestore.CustomizableEdges = customizableEdges5;
            btnRestore.DisabledState.BorderColor = Color.FromArgb(227, 203, 184);
            btnRestore.DisabledState.FillColor = Color.FromArgb(243, 230, 213);
            btnRestore.DisabledState.ForeColor = Color.FromArgb(125, 85, 96);
            btnRestore.Enabled = false;
            btnRestore.FillColor = Color.FromArgb(128, 0, 32);
            btnRestore.FocusedColor = Color.FromArgb(160, 20, 56);
            btnRestore.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRestore.ForeColor = Color.White;
            btnRestore.HoverState.FillColor = Color.FromArgb(160, 20, 56);
            btnRestore.HoverState.ForeColor = Color.White;
            btnRestore.Location = new Point(0, 16);
            btnRestore.Margin = new Padding(0, 16, 0, 0);
            btnRestore.MaximumSize = new Size(32767, 42);
            btnRestore.Name = "btnRestore";
            btnRestore.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnRestore.Size = new Size(128, 42);
            btnRestore.TabIndex = 0;
            btnRestore.Text = "↶  Restore";
            btnRestore.Click += btnRestore_Click;
            // 
            // lblSelectionHint
            // 
            lblSelectionHint.AutoEllipsis = true;
            lblSelectionHint.BackColor = Color.Transparent;
            lblSelectionHint.Dock = DockStyle.Fill;
            lblSelectionHint.Font = new Font("Segoe UI", 9F);
            lblSelectionHint.ForeColor = Color.FromArgb(125, 85, 96);
            lblSelectionHint.Location = new Point(160, 14);
            lblSelectionHint.Margin = new Padding(12, 14, 0, 0);
            lblSelectionHint.Name = "lblSelectionHint";
            lblSelectionHint.Size = new Size(780, 63);
            lblSelectionHint.TabIndex = 1;
            lblSelectionHint.Text = "Select one book to restore.";
            lblSelectionHint.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // actionSeparator
            // 
            actionSeparator.BackColor = Color.FromArgb(227, 203, 184);
            actionSeparator.Dock = DockStyle.Top;
            actionSeparator.Location = new Point(3, 3);
            actionSeparator.Name = "actionSeparator";
            actionSeparator.Size = new Size(934, 1);
            actionSeparator.TabIndex = 2;
            // 
            // UnavailableBooksForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(255, 249, 242);
            ClientSize = new Size(1000, 650);
            Controls.Add(designRoot);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(850, 560);
            Name = "UnavailableBooksForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Removed books";
            designRoot.ResumeLayout(false);
            headingLayout.ResumeLayout(false);
            searchLayout.ResumeLayout(false);
            recordsCard.ResumeLayout(false);
            recordsLayout.ResumeLayout(false);
            catalogHeader.ResumeLayout(false);
            recordsViewport.ResumeLayout(false);
            recordsList.ResumeLayout(false);
            emptyState.ResumeLayout(false);
            designActions.ResumeLayout(false);
            restoreActions.ResumeLayout(false);
            ResumeLayout(false);
        }
        #endregion
        private TableLayoutPanel designRoot = null!;
        private TableLayoutPanel headingLayout = null!;
        private Label designHeading = null!;
        private Label lblSubtitle = null!;
        private TableLayoutPanel searchLayout = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch = null!;
        private Label lblRemovedCount = null!;
        private Guna.UI2.WinForms.Guna2Panel recordsCard = null!;
        private TableLayoutPanel recordsLayout = null!;
        private TableLayoutPanel catalogHeader = null!;
        private Label lblCatalogHeader = null!;
        private Label lblCategoryHeader = null!;
        private Label lblRemovedHeader = null!;
        private Panel recordsViewport = null!;
        private Panel recordsList = null!;
        private Library_Management_System_v0._1.Controls.ArchivedBookRow designRowTemplate = null!;
        private TableLayoutPanel emptyState = null!;
        private Label lblEmptyTitle = null!;
        private Label lblEmptyMessage = null!;
        private TableLayoutPanel designActions = null!;
        private Panel actionSeparator = null!;
        private TableLayoutPanel restoreActions = null!;
        private Guna.UI2.WinForms.Guna2Button btnRestore = null!;
        private Label lblSelectionHint = null!;
    }
}

