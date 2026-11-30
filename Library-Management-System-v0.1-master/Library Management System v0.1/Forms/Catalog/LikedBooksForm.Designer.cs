#nullable disable
namespace Library_Management_System_v0._1.Forms.Catalog
{
    partial class LikedBooksForm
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
            collection = new StudentCatalogSurface();
            SuspendLayout();
            // 
            // collection
            // 
            collection.BackColor = Color.FromArgb(255, 249, 242);
            collection.Dock = DockStyle.Fill;
            collection.Font = new Font("Segoe UI", 10F);
            collection.IsLikedScreen = true;
            collection.Location = new Point(0, 0);
            collection.Margin = new Padding(0);
            collection.Name = "collection";
            collection.Size = new Size(1102, 845);
            collection.TabIndex = 0;
            // 
            // LikedBooksForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(255, 249, 242);
            ClientSize = new Size(1102, 845);
            Controls.Add(collection);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(740, 620);
            Name = "LikedBooksForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Liked books";
            ResumeLayout(false);
        }
        #endregion
        private StudentCatalogSurface collection;
    }
}

