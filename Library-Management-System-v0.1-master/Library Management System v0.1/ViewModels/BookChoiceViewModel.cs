namespace Library_Management_System_v0._1.ViewModels;

public sealed class BookChoiceViewModel
{
    public string BookID { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Author { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public int AvailableQuantity { get; init; }
}
