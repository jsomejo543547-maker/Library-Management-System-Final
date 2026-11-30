#nullable enable
namespace Library_Management_System_v0._1.Controls
{
    partial class InventorySummaryPill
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
            surface = new Guna.UI2.WinForms.Guna2Panel();
            textLayout = new TableLayoutPanel();
            lblValue = new Label();
            lblCaption = new Label();
            surface.SuspendLayout();
            textLayout.SuspendLayout();
            SuspendLayout();
            surface.Name = "surface";
            surface.Dock = DockStyle.Fill;
            surface.Margin = new Padding(0);
            surface.FillColor = Color.FromArgb(243, 230, 213);
            surface.BackColor = Color.Transparent;
            surface.BorderRadius = 12;
            surface.BorderThickness = 0;
            surface.BorderColor = Color.FromArgb(227, 203, 184);
            surface.Padding = new Padding(14, 0, 12, 0);
            textLayout.Name = "textLayout";
            textLayout.Dock = DockStyle.Fill;
            textLayout.Margin = new Padding(0);
            textLayout.ColumnCount = 2;
            textLayout.RowCount = 1;
            textLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize, 0F));
            textLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            textLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            lblValue.Name = "lblValue";
            lblValue.AutoSize = true;
            lblValue.Text = "—";
            lblValue.Dock = DockStyle.Fill;
            lblValue.AutoEllipsis = true;
            lblValue.Margin = new Padding(0, 0, 8, 0);
            lblValue.BackColor = Color.Transparent;
            lblValue.ForeColor = Color.FromArgb(128, 0, 32);
            lblValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblValue.TextAlign = ContentAlignment.MiddleLeft;
            lblCaption.Name = "lblCaption";
            lblCaption.Text = "Active titles";
            lblCaption.Dock = DockStyle.Fill;
            lblCaption.AutoEllipsis = true;
            lblCaption.Margin = new Padding(0);
            lblCaption.BackColor = Color.Transparent;
            lblCaption.ForeColor = Color.FromArgb(128, 0, 32);
            lblCaption.Font = new Font("Segoe UI", 9F);
            lblCaption.TextAlign = ContentAlignment.MiddleLeft;
            textLayout.Controls.Add(lblValue, 0, 0);
            textLayout.Controls.Add(lblCaption, 1, 0);
            surface.Controls.Add(textLayout);
            Controls.Add(surface);
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.Transparent;
            Font = new Font("Segoe UI", 10F);
            Name = "InventorySummaryPill";
            Size = new Size(180, 40);
            MinimumSize = new Size(180, 40);
            TabStop = false;
            textLayout.ResumeLayout(false);
            textLayout.PerformLayout();
            surface.ResumeLayout(false);
            surface.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
        private Guna.UI2.WinForms.Guna2Panel surface = null!;
        private TableLayoutPanel textLayout = null!;
        private Label lblValue = null!;
        private Label lblCaption = null!;
    }
}

