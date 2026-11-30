using System.ComponentModel;

using System.Drawing.Drawing2D;

namespace Library_Management_System_v0._1.Controls
{
    /// <summary>Designer-visible receipt card with data properties for a selected loan.</summary>
    [DesignerCategory("Code")]
    [ToolboxItem(true)]
    public partial class ReceiptPaper : UserControl
    {
        private string _libraryName = "Student library";
        private string _receiptNo = string.Empty;
        private string _studentName = string.Empty;
        private string _bookTitle = string.Empty;
        private DateTime _borrowedDate = DateTime.MinValue;
        private DateTime _dueDate = DateTime.MinValue;

        public ReceiptPaper()
        {
            InitializeComponent();
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(360, 390);
            MinimumSize = new Size(320, 365);
            MaximumSize = new Size(360, 0);
            UpdateLabels();
        }

        [Category("Receipt"), DefaultValue("Student library")]
        public string LibraryName { get => _libraryName; set { _libraryName = value ?? string.Empty; UpdateLabels(); } }
        [Category("Receipt"), DefaultValue("")]
        public string ReceiptNo { get => _receiptNo; set { _receiptNo = value ?? string.Empty; UpdateLabels(); } }
        [Category("Receipt"), DefaultValue("")]
        public string StudentName { get => _studentName; set { _studentName = value ?? string.Empty; UpdateLabels(); } }
        [Category("Receipt"), DefaultValue("")]
        public string BookTitle { get => _bookTitle; set { _bookTitle = value ?? string.Empty; UpdateLabels(); } }
        [Category("Receipt"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime BorrowedDate { get => _borrowedDate; set { _borrowedDate = value; UpdateLabels(); } }
        [Category("Receipt"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime DueDate { get => _dueDate; set { _dueDate = value; UpdateLabels(); } }

        public void ClearReceipt()
        {
            _receiptNo = _studentName = _bookTitle = string.Empty;
            _borrowedDate = _dueDate = DateTime.MinValue;
            UpdateLabels();
        }

        private void UpdateLabels()
        {
            if (lblLibraryName == null) return;
            lblLibraryName.Text = _libraryName;
            lblReceiptNo.Text = _receiptNo;
            lblStudent.Text = _studentName;
            lblBook.Text = _bookTitle;
            lblBorrowed.Text = _borrowedDate == DateTime.MinValue ? string.Empty : _borrowedDate.ToString("MMM d, yyyy");
            lblDueDate.Text = _dueDate == DateTime.MinValue ? string.Empty : _dueDate.ToString("MMM d, yyyy");
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float scale = DeviceDpi / 96f;
            using var shadowPath = DrawingHelpers.RoundedRectangle(
                new RectangleF(4 * scale, 7 * scale, Width - 9 * scale, Height - 12 * scale), 7 * scale);
            using (var shadow = new SolidBrush(Color.FromArgb(30, ThemeTokens.Ink))) g.FillPath(shadow, shadowPath);
            using var paperPath = DrawingHelpers.RoundedRectangle(
                new RectangleF(2 * scale, 2 * scale, Width - 7 * scale, Height - 10 * scale), 7 * scale);
            using (var paper = new SolidBrush(Color.White)) g.FillPath(paper, paperPath);
            using (var outline = new Pen(ThemeTokens.Line, scale)) g.DrawPath(outline, paperPath);

            using var topPath = new GraphicsPath();
            topPath.AddArc(2 * scale, 2 * scale, 14 * scale, 14 * scale, 180, 90);
            topPath.AddArc(Width - 21 * scale, 2 * scale, 14 * scale, 14 * scale, 270, 90);
            topPath.AddLine(Width - 7 * scale, 9 * scale, Width - 7 * scale, 11 * scale);
            topPath.AddLine(Width - 7 * scale, 11 * scale, 2 * scale, 11 * scale);
            topPath.CloseFigure();
            using var top = new SolidBrush(ThemeTokens.Maroon);
            g.FillPath(top, topPath);
        }
    }
}
