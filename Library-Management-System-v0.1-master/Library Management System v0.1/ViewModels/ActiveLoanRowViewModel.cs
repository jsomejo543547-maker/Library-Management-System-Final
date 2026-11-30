namespace Library_Management_System_v0._1.ViewModels;

public sealed class ActiveLoanRowViewModel
{
    public int BorrowID { get; init; }
    public string BookID { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public int StudentID { get; init; }
    public string StudentName { get; init; } = string.Empty;
    public DateTime BorrowDate { get; init; }
    public DateTime DueDate { get; init; }
    public DateTime? ReturnDate { get; init; }
    public string Status { get; init; } = string.Empty;
}
