namespace Library_Management_System_v0._1.ViewModels;

public sealed class StudentListItemViewModel
{
    public int UserID { get; init; }
    public string Username { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string Role { get; init; } = "Student";
    public int Borrowed { get; init; }
}
