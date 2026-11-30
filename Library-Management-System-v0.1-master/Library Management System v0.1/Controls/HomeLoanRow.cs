using Library_Management_System_v0._1.ViewModels;
namespace Library_Management_System_v0._1.Controls;

public partial class HomeLoanRow : UserControl
{
    public HomeLoanRow() => InitializeComponent();
    public void Bind(BorrowedBookRowViewModel loan, DateTime today)
    {
        lblTitle.Text = string.IsNullOrWhiteSpace(loan.Title) ? "Untitled book" : loan.Title;
        lblAuthor.Text = string.IsNullOrWhiteSpace(loan.Author) ? "Author unavailable" : loan.Author;
        lblBorrowed.Text = loan.BorrowDate == default ? "Borrowed date unavailable" : $"Borrowed {loan.BorrowDate:MMM d, yyyy}";
        lblDue.Text = loan.DueDate == default ? "Date unavailable" : loan.DueDate.ToString("MMM d, yyyy");
        bool invalid = loan.BorrowDate == default || loan.DueDate == default || loan.DueDate.Date < loan.BorrowDate.Date;
        bool overdue = DashboardLoanTiming.IsOverdue(loan.DueDate,today);
        bool soon = DashboardLoanTiming.IsDueSoon(loan.DueDate,today);
        lblState.Text = invalid ? "Check dates" : overdue ? "Overdue" : soon ? "Due soon" : "On time";
        lblState.ForeColor = invalid || overdue ? Color.FromArgb(179,38,30) : soon ? Color.FromArgb(138, 90, 0) : Color.FromArgb(46, 125, 79);
        statusSurface.FillColor = invalid || overdue ? Color.FromArgb(251,227,225) : soon ? Color.FromArgb(255,240,214) : Color.FromArgb(227,242,232);
        loanProgress.Value = DashboardLoanTiming.Progress(loan.BorrowDate,loan.DueDate,today);
        loanProgress.ProgressColor = loanProgress.ProgressColor2 = overdue ? Color.FromArgb(179,38,30) : soon ? Color.FromArgb(200,132,41) : Color.FromArgb(128,0,32);
        rowTip.SetToolTip(lblTitle,loan.Title);rowTip.SetToolTip(lblAuthor,loan.Author);
        AccessibleName = $"{lblTitle.Text}, {lblAuthor.Text}, due {lblDue.Text}, {lblState.Text}";
    }
}
