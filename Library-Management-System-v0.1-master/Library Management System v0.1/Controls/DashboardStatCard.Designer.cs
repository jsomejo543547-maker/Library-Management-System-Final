#nullable enable
namespace Library_Management_System_v0._1.Controls
{
    partial class DashboardStatCard
    {
        private System.ComponentModel.IContainer? components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                valueFont?.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            surface = new Guna.UI2.WinForms.Guna2Panel();
            warningStripe = new Panel();
            metricLayout = new TableLayoutPanel();
            lblCaption = new Label();
            lblValue = new Label();
            lblHint = new Label();
            metricHeader = new TableLayoutPanel();
            metricIcon = new DashboardIcon();
            surface.SuspendLayout();
            warningStripe.SuspendLayout();
            metricLayout.SuspendLayout();
            SuspendLayout();
            surface.Name = "surface";
            surface.Dock = DockStyle.Fill;
            surface.Margin = new Padding(0);
            surface.FillColor = Color.FromArgb(243, 230, 213);
            surface.BackColor = Color.Transparent;
            surface.BorderRadius = 12;
            surface.BorderThickness = 1;
            surface.BorderColor = Color.FromArgb(227, 203, 184);
            surface.Padding = new Padding(0);
            warningStripe.Name = "warningStripe";
            warningStripe.Dock = DockStyle.Left;
            warningStripe.Width = 4;
            warningStripe.BackColor = Color.FromArgb(179, 38, 30);
            warningStripe.Visible = false;
            metricLayout.Name = "metricLayout";
            metricLayout.Dock = DockStyle.Fill;
            metricLayout.Margin = new Padding(0);
            metricLayout.ColumnCount = 1;
            metricLayout.RowCount = 3;
            metricLayout.Padding = new Padding(14, 10, 14, 10);
            metricLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            metricLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            metricLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            metricLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            lblCaption.Name = "lblCaption";
            lblCaption.Text = "Statistic";
            lblCaption.Dock = DockStyle.Fill;
            lblCaption.AutoEllipsis = true;
            lblCaption.Margin = new Padding(0);
            lblCaption.BackColor = Color.Transparent;
            lblCaption.ForeColor = Color.FromArgb(125, 85, 96);
            lblCaption.Font = new Font("Segoe UI", 9F);
            lblCaption.TextAlign = ContentAlignment.MiddleLeft;
            lblValue.Name = "lblValue";
            lblValue.Text = "—";
            lblValue.Dock = DockStyle.Fill;
            lblValue.AutoEllipsis = true;
            lblValue.Margin = new Padding(0);
            lblValue.BackColor = Color.Transparent;
            lblValue.ForeColor = Color.FromArgb(128, 0, 32);
            lblValue.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblValue.TextAlign = ContentAlignment.MiddleLeft;
            lblValue.Font = new Font("Georgia", 24F, FontStyle.Bold);
            lblHint.Name = "lblHint";
            lblHint.Text = "Database-backed value";
            lblHint.Dock = DockStyle.Fill;
            lblHint.AutoEllipsis = true;
            lblHint.Margin = new Padding(0);
            lblHint.BackColor = Color.Transparent;
            lblHint.ForeColor = Color.FromArgb(125, 85, 96);
            lblHint.Font = new Font("Segoe UI", 9F);
            lblHint.TextAlign = ContentAlignment.MiddleLeft;
            lblHint.TextAlign = ContentAlignment.TopLeft;
            lblHint.UseMnemonic = false;
            metricHeader.Dock = DockStyle.Fill;
            metricHeader.Margin = new Padding(0);
            metricHeader.ColumnCount = 2;
            metricHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            metricHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
            metricHeader.RowCount = 1;
            metricHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            metricIcon.Dock = DockStyle.Fill;
            metricIcon.Margin = new Padding(0);
            metricIcon.ForeColor = Color.FromArgb(128, 0, 32);
            metricIcon.Icon = VectorIcon.Book;
            metricHeader.Controls.Add(lblCaption, 0, 0);
            metricHeader.Controls.Add(metricIcon, 1, 0);
            metricLayout.Controls.Add(metricHeader, 0, 0);
            metricLayout.Controls.Add(lblValue, 0, 1);
            metricLayout.Controls.Add(lblHint, 0, 2);
            surface.Controls.Add(metricLayout);
            surface.Controls.Add(warningStripe);
            Controls.Add(surface);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Inherit;
            BackColor = Color.FromArgb(255, 249, 242);
            Font = new Font("Segoe UI", 10F);
            Size = new Size(200, 140);
            MinimumSize = new Size(170, 140);
            Name = "DashboardStatCard";
            TabStop = false;
            metricLayout.ResumeLayout(false);
            metricLayout.PerformLayout();
            warningStripe.ResumeLayout(false);
            warningStripe.PerformLayout();
            surface.ResumeLayout(false);
            surface.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
        private Guna.UI2.WinForms.Guna2Panel surface = null!;
        private Panel warningStripe = null!;
        private TableLayoutPanel metricLayout = null!;
        private Label lblCaption = null!;
        private Label lblValue = null!;
        private Label lblHint = null!;
        private TableLayoutPanel metricHeader = null!;
        private DashboardIcon metricIcon = null!;
    }
}

