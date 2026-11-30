#nullable disable
namespace Library_Management_System_v0._1.Controls;

partial class ReturnLoansGrid
{
    private System.ComponentModel.IContainer components = null;
    private DataGridViewTextBoxColumn borrowId;
    private DataGridViewTextBoxColumn bookId;
    private DataGridViewTextBoxColumn title;
    private DataGridViewTextBoxColumn studentId;
    private DataGridViewTextBoxColumn student;
    private DataGridViewTextBoxColumn borrowed;
    private DataGridViewTextBoxColumn due;
    private DataGridViewTextBoxColumn returned;
    private DataGridViewTextBoxColumn status;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        borrowId = new DataGridViewTextBoxColumn();
        bookId = new DataGridViewTextBoxColumn();
        title = new DataGridViewTextBoxColumn();
        studentId = new DataGridViewTextBoxColumn();
        student = new DataGridViewTextBoxColumn();
        borrowed = new DataGridViewTextBoxColumn();
        due = new DataGridViewTextBoxColumn();
        returned = new DataGridViewTextBoxColumn();
        status = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)this).BeginInit();
        SuspendLayout();
        AutoGenerateColumns = false;
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        AllowUserToAddRows = false;
        AllowUserToDeleteRows = false;
        ReadOnly = true;
        ColumnHeadersVisible = true;
        RowHeadersVisible = false;
        base.Columns.AddRange(new DataGridViewColumn[] { borrowId, bookId, title, studentId, student, borrowed, due, returned, status });
        borrowId.Name = "BorrowID";
        borrowId.DataPropertyName = "BorrowID";
        borrowId.HeaderText = "Borrow ID";
        borrowId.ReadOnly = true;
        borrowId.Visible = false;
        bookId.Name = "BookID";
        bookId.DataPropertyName = "BookID";
        bookId.HeaderText = "Book ID";
        bookId.ReadOnly = true;
        bookId.Visible = false;
        title.Name = "Title";
        title.DataPropertyName = "Title";
        title.HeaderText = "Book";
        title.ReadOnly = true;
        title.FillWeight = 35F;
        title.MinimumWidth = 175;
        studentId.Name = "StudentID";
        studentId.DataPropertyName = "StudentID";
        studentId.HeaderText = "Student ID";
        studentId.ReadOnly = true;
        studentId.Visible = false;
        student.Name = "StudentName";
        student.DataPropertyName = "StudentName";
        student.HeaderText = "Student";
        student.ReadOnly = true;
        student.FillWeight = 25F;
        student.MinimumWidth = 120;
        borrowed.Name = "BorrowDate";
        borrowed.DataPropertyName = "BorrowDate";
        borrowed.HeaderText = "Borrowed";
        borrowed.ReadOnly = true;
        borrowed.Visible = false;
        due.Name = "DueDate";
        due.DataPropertyName = "DueDate";
        due.HeaderText = "Due date";
        due.ReadOnly = true;
        due.FillWeight = 20F;
        due.MinimumWidth = 110;
        due.DefaultCellStyle.Format = "MMM dd, yyyy";
        returned.Name = "ReturnDate";
        returned.DataPropertyName = "ReturnDate";
        returned.HeaderText = "Returned";
        returned.ReadOnly = true;
        returned.Visible = false;
        status.Name = "Status";
        status.DataPropertyName = "Status";
        status.HeaderText = "Status";
        status.ReadOnly = true;
        status.FillWeight = 20F;
        status.MinimumWidth = 110;
        Name = "ReturnLoansGrid";
        Font = new Font("Segoe UI", 10F);
        BackgroundColor = Color.White;
        BorderStyle = BorderStyle.None;
        GridColor = Color.FromArgb(240, 226, 213);
        EnableHeadersVisualStyles = false;
        ColumnHeadersHeight = 40;
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(243, 230, 213);
        ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(128, 0, 32);
        ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        DefaultCellStyle.BackColor = Color.White;
        DefaultCellStyle.ForeColor = Color.FromArgb(43, 11, 20);
        DefaultCellStyle.SelectionBackColor = Color.FromArgb(249, 227, 232);
        DefaultCellStyle.SelectionForeColor = Color.FromArgb(43, 11, 20);
        SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        MultiSelect = false;
        ScrollBars = ScrollBars.Both;
        RowTemplate.Height = 58;
        Size = new Size(700, 360);
        ((System.ComponentModel.ISupportInitialize)this).EndInit();
        ResumeLayout(false);
    }
}
