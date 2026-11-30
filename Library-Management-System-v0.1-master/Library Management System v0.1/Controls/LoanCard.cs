using System.ComponentModel;

namespace Library_Management_System_v0._1.Controls;

[ToolboxItem(true)]
public partial class LoanCard : UserControl
{
    private string _title = "Book title";
    private string _author = "Author";
    private Color _coverColor = ThemeTokens.Maroon;
    private DateTime _borrowedDate;
    private DateTime _dueDate;
    private string _recordStatus = "Borrowed";

    public LoanCard() { InitializeComponent(); UpdateDisplay(); }

    [Category("Data"), DefaultValue("Book title")]
    public string Title { get => _title; set { _title = value ?? string.Empty; UpdateDisplay(); } }
    [Category("Data"), DefaultValue("Author")]
    public string Author { get => _author; set { _author = value ?? string.Empty; UpdateDisplay(); } }
    [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color CoverColor { get => _coverColor; set { _coverColor = value; UpdateDisplay(); } }
    [Category("Data"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public DateTime BorrowedDate { get => _borrowedDate; set { _borrowedDate = value; UpdateDisplay(); } }
    [Category("Data"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public DateTime DueDate { get => _dueDate; set { _dueDate = value; UpdateDisplay(); } }
    [Category("Data"), DefaultValue("Borrowed")]
    public string RecordStatus { get => _recordStatus; set { _recordStatus = value ?? string.Empty; UpdateDisplay(); } }

    private void UpdateDisplay()
    {
        if (cardSurface is null) return;
        bookTitle.Text = _title;
        bookDetails.Text = _borrowedDate == default ? _author + " · Borrowed date" : $"{_author} · Borrowed {_borrowedDate:MMM d, yyyy}";
        dueDate.Text = _dueDate == default ? "Due date" : _dueDate.ToString("MMM d, yyyy");
        cover.FillColor = _coverColor;
        if (_dueDate == default || _borrowedDate == default)
        {
            statusText.Text = "Due status";
            statusBadge.FillColor = ThemeTokens.Cream;
            statusText.ForeColor = ThemeTokens.Maroon;
            loanProgress.Value = 0;
            return;
        }
        int days = (_dueDate.Date - DateTime.Today).Days;
        bool overdue = days < 0;
        if (overdue)
        {
            int late = Math.Max(1, -days);
            statusText.Text = $"Overdue {late} day{(late == 1 ? "" : "s")}";
            statusBadge.FillColor = ThemeTokens.OverdueFill;
            statusText.ForeColor = ThemeTokens.Error;
            loanProgress.ProgressColor = ThemeTokens.Error;
            loanProgress.ProgressColor2 = ThemeTokens.Error;
        }
        else if (days <= 2)
        {
            statusText.Text = days == 0 ? "Due today" : $"{days} day{(days == 1 ? "" : "s")} left";
            statusBadge.FillColor = ThemeTokens.DueSoonFill;
            statusText.ForeColor = ThemeTokens.DueSoonText;
            loanProgress.ProgressColor = Color.FromArgb(217, 138, 43);
            loanProgress.ProgressColor2 = Color.FromArgb(217, 138, 43);
        }
        else
        {
            statusText.Text = $"{days} days left";
            statusBadge.FillColor = ThemeTokens.OnTimeFill;
            statusText.ForeColor = ThemeTokens.Available;
            loanProgress.ProgressColor = ThemeTokens.Maroon;
            loanProgress.ProgressColor2 = ThemeTokens.Maroon;
        }
        int period = Math.Max(1, (_dueDate.Date - _borrowedDate.Date).Days);
        int elapsed = (DateTime.Today - _borrowedDate.Date).Days;
        loanProgress.Value = Math.Clamp((int)Math.Round(100d * elapsed / period), 0, 100);
    }
}
