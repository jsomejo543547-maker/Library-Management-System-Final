#nullable disable
namespace Library_Management_System_v0._1.Forms.Catalog
{
    partial class BookCatalogForm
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
            collection = new StudentCatalogSurface();

            SuspendLayout();
            collection.Name = "collection";
            collection.Dock = DockStyle.Fill;
            collection.Margin = new Padding(0);
            collection.IsLikedScreen = false;
            this.Controls.Add(collection);
            this.Text = "Book catalog";
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            DoubleBuffered = true;
            BackColor = Color.FromArgb(255, 249, 242);
            Font = new Font("Segoe UI", 10F);
            Name = "BookCatalogForm";
            ClientSize = new Size(1102, 850);
            MinimumSize = new Size(740, 620);
            StartPosition = FormStartPosition.CenterScreen;

            ResumeLayout(true);
        }
        #endregion
        private StudentCatalogSurface collection;
    }
}

