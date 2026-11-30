namespace Library_Management_System_v0._1.Domain;

/// <summary>Library book data used by the catalog and persistence layers.</summary>
public sealed class Book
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
    public DateTime? ArchivedAt { get; init; }
    public string Status { get; init; } = string.Empty;
}

public enum BorrowOutcome
{
    Success,
    StudentUnavailable,
    AlreadyBorrowed,
    BookUnavailable
}

public enum BookUpdateOutcome { Updated, NotFound, QuantityBelowBorrowedCopies }
