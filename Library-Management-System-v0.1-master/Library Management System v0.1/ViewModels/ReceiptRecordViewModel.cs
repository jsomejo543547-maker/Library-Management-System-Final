namespace Library_Management_System_v0._1.ViewModels;

public sealed class ReceiptRecordViewModel
{
    public int BorrowID { get; init; }
    public string BookID { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string StudentName { get; init; } = string.Empty;
    public DateTime BorrowDate { get; init; }
    public DateTime DueDate { get; init; }
    public string Status { get; init; } = string.Empty;
    public string DisplayText => $"BR-{BorrowID:D4}  ·  {Title} — {StudentName}";
}
