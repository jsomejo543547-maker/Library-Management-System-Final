#nullable disable
namespace Library_Management_System_v0._1.Controls
{
    partial class DashboardQuickLink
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
            surface = new Guna.UI2.WinForms.Guna2Panel();
            linkLayout = new TableLayoutPanel();
            linkIcon = new DashboardIcon();
            arrowIcon = new DashboardIcon();
            textLayout = new TableLayoutPanel();
            lblTitle = new Label();
            lblDescription = new Label();
            surface.SuspendLayout();
            linkLayout.SuspendLayout();
            textLayout.SuspendLayout();
            SuspendLayout();
            surface.Name = "surface";
            surface.Dock = DockStyle.Fill;
            surface.Height = 52;
            surface.Margin = new Padding(0);
            surface.Padding = new Padding(8, 4, 8, 4);
            surface.BorderRadius = 12;
            surface.BorderThickness = 1;
            surface.BorderColor = Color.FromArgb(227, 203, 184);
            surface.FillColor = Color.FromArgb(255, 249, 242);
            surface.BorderColor = Color.FromArgb(227, 203, 184);
            linkLayout.Name = "linkLayout";
            linkLayout.Dock = DockStyle.Fill;
            linkLayout.Margin = new Padding(0);
            linkLayout.ColumnCount = 3;
            linkLayout.RowCount = 1;
            linkLayout.BackColor = Color.Transparent;
            linkLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 32F));
            linkLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            linkLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 24F));
            linkLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            linkIcon.Name = "linkIcon";
            linkIcon.Icon = VectorIcon.Book;
            linkIcon.ForeColor = Color.FromArgb(128, 0, 32);
            linkIcon.Dock = DockStyle.Fill;
            linkIcon.Margin = new Padding(0);
            arrowIcon.Name = "arrowIcon";
            arrowIcon.Icon = VectorIcon.Arrow;
            arrowIcon.ForeColor = Color.FromArgb(128, 0, 32);
            arrowIcon.Dock = DockStyle.Fill;
            arrowIcon.Margin = new Padding(0);
            textLayout.Name = "textLayout";
            textLayout.Dock = DockStyle.Fill;
            textLayout.Margin = new Padding(0);
            textLayout.ColumnCount = 1;
            textLayout.RowCount = 2;
            textLayout.BackColor = Color.Transparent;
            textLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            textLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
            textLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
            textLayout.Padding = new Padding(8, 0, 0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Quick access";
            lblTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(43, 11, 20);
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Margin = new Padding(0);
            lblTitle.AutoEllipsis = true;
            lblTitle.UseMnemonic = false;
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblDescription.Name = "lblDescription";
            lblDescription.Text = "Open the existing screen";
            lblDescription.Font = new Font("Segoe UI", 9F);
            lblDescription.ForeColor = Color.FromArgb(125, 85, 96);
            lblDescription.BackColor = Color.Transparent;
            lblDescription.Dock = DockStyle.Fill;
            lblDescription.Margin = new Padding(0);
            lblDescription.AutoEllipsis = true;
            lblDescription.UseMnemonic = false;
            lblDescription.TextAlign = ContentAlignment.MiddleLeft;
            textLayout.Controls.Add(lblTitle, 0, 0);
            textLayout.Controls.Add(lblDescription, 0, 1);
            linkLayout.Controls.Add(linkIcon, 0, 0);
            linkLayout.Controls.Add(textLayout, 1, 0);
            linkLayout.Controls.Add(arrowIcon, 2, 0);
            surface.Controls.Add(linkLayout);
            this.Controls.Add(surface);
            surface.Click += Link_Click;
            surface.MouseEnter += Link_MouseEnter;
            surface.MouseLeave += Link_MouseLeave;
            surface.Cursor = Cursors.Hand;
            linkLayout.Click += Link_Click;
            linkLayout.MouseEnter += Link_MouseEnter;
            linkLayout.MouseLeave += Link_MouseLeave;
            linkLayout.Cursor = Cursors.Hand;
            textLayout.Click += Link_Click;
            textLayout.MouseEnter += Link_MouseEnter;
            textLayout.MouseLeave += Link_MouseLeave;
            textLayout.Cursor = Cursors.Hand;
            linkIcon.Click += Link_Click;
            linkIcon.MouseEnter += Link_MouseEnter;
            linkIcon.MouseLeave += Link_MouseLeave;
            linkIcon.Cursor = Cursors.Hand;
            arrowIcon.Click += Link_Click;
            arrowIcon.MouseEnter += Link_MouseEnter;
            arrowIcon.MouseLeave += Link_MouseLeave;
            arrowIcon.Cursor = Cursors.Hand;
            lblTitle.Click += Link_Click;
            lblTitle.MouseEnter += Link_MouseEnter;
            lblTitle.MouseLeave += Link_MouseLeave;
            lblTitle.Cursor = Cursors.Hand;
            lblDescription.Click += Link_Click;
            lblDescription.MouseEnter += Link_MouseEnter;
            lblDescription.MouseLeave += Link_MouseLeave;
            lblDescription.Cursor = Cursors.Hand;
            this.TabStop = true;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Inherit;
            DoubleBuffered = true;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);
            Name = "DashboardQuickLink";
            Size = new Size(320, 52);
            surface.ResumeLayout(true);
            linkLayout.ResumeLayout(true);
            textLayout.ResumeLayout(true);
            ResumeLayout(true);
        }
        #endregion
        private Guna.UI2.WinForms.Guna2Panel surface;
        private TableLayoutPanel linkLayout;
        private DashboardIcon linkIcon;
        private DashboardIcon arrowIcon;
        private TableLayoutPanel textLayout;
        private Label lblTitle;
        private Label lblDescription;
    }
}

