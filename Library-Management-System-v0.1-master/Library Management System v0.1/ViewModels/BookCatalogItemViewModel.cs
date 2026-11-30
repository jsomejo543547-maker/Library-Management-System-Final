namespace Library_Management_System_v0._1.ViewModels;

/// <summary>Display-ready catalog row; property names retain the grid's existing column keys.</summary>
public sealed class BookCatalogItemViewModel
{
    public string BookID { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Author { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public int AvailableQuantity { get; init; }
    public int Likes { get; init; }
    public int Views { get; init; }
    public bool IsLiked { get; init; }
}
