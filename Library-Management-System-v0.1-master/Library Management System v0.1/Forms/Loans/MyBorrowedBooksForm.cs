using Library_Management_System_v0._1.ViewModels;
using System.ComponentModel;

namespace Library_Management_System_v0._1.Forms.Loans
{
    public partial class MyBorrowedBooksForm : Form, IMyBorrowedBooksView, IStudentContentPage
    {
        private readonly FormDataRefresh _updates;
        private MyBorrowedBooksPresenter? _presenter;
        public int studentID;

        public MyBorrowedBooksForm() : this(0) { }

        public MyBorrowedBooksForm(int studentID)
        {
            InitializeComponent();
            this.studentID = studentID;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode)
            {
                _updates = null!;
                return;
            }
            _updates = new FormDataRefresh(this, LibraryData.Loans | LibraryData.Books, LoadBorrowedBooks);
        }

        internal void AttachPresenter(MyBorrowedBooksPresenter presenter) => _presenter = presenter;
        Task IStudentContentPage.RefreshContentAsync() => _updates?.RefreshAsync() ?? Task.CompletedTask;

        int IMyBorrowedBooksView.StudentId => studentID;
        void IMyBorrowedBooksView.BindBorrowings(IReadOnlyList<BorrowedBookRowViewModel> records)
        {
            var loans = records.ToList();
            DateTime today = DateTime.Today;
            bool IsOverdue(BorrowedBookRowViewModel row) => row.DueDate.Date < today;

            statCurrentLoans.Count = loans.Count;
            statDueSoon.Count = loans.Count(row => !IsOverdue(row) && (row.DueDate.Date - today).Days <= 2);
            statOverdue.Count = loans.Count(IsOverdue);

            dgvBorrowedBooks.SuspendLayout();
            try
            {
                foreach (Control control in dgvBorrowedBooks.Controls.Cast<Control>().Where(control => control != emptyState).ToArray())
                {
                    dgvBorrowedBooks.Controls.Remove(control);
                    control.Dispose(); // Replace the designer template or previous data cards.
                }

                emptyState.Visible = loans.Count == 0;
                if (loans.Count > 0)
                {
                    Color[] covers =
                    [
                        ColorTranslator.FromHtml("#800020"), ColorTranslator.FromHtml("#2F4858"),
                        ColorTranslator.FromHtml("#1F5C4A"), ColorTranslator.FromHtml("#173A66")
                    ];
                    for (int i = 0; i < loans.Count; i++)
                    {
                        var row = loans[i];
                        var card = new LoanCard
                        {
                            Name = $"loanCard{row.BorrowID}",
                            Title = row.Title,
                            Author = row.Author,
                            CoverColor = covers[i % covers.Length],
                            BorrowedDate = row.BorrowDate,
                            DueDate = row.DueDate,
                            RecordStatus = row.Status,
                            Width = Math.Max(540, dgvBorrowedBooks.ClientSize.Width - 28),
                            Height = 112,
                            Margin = new Padding(0, 0, 0, 12)
                        };
                        dgvBorrowedBooks.Controls.Add(card);
                    }
                }
                ResizeLoanCards();
            }
            finally
            {
                dgvBorrowedBooks.ResumeLayout(true);
            }
        }

        private void dgvBorrowedBooks_SizeChanged(object? sender, EventArgs e) => ResizeLoanCards();

        private void ResizeLoanCards()
        {
            if (dgvBorrowedBooks is null) return;
            if (emptyState is not null) emptyState.Width = Math.Max(320, dgvBorrowedBooks.ClientSize.Width - 28);
            int width = Math.Max(540, dgvBorrowedBooks.ClientSize.Width - 28);
            foreach (Control control in dgvBorrowedBooks.Controls)
                if (control is LoanCard) control.Width = width;
            dgvBorrowedBooks.PerformLayout();
        }

        private async Task LoadBorrowedBooks()
        {
            if (_presenter is null) return;
            await _presenter.LoadAsync(_updates.Token);
        }

    }
}
