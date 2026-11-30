namespace Library_Management_System_v0._1.ViewModels;

public sealed class LibrarianDashboardViewModel
{
    public long TotalBookCopies { get; init; }
    public long AvailableCopies { get; init; }
    public long OutstandingLoans { get; init; }
    public long ActiveAccounts { get; init; }
    public long OverdueLoans { get; init; }
    public long DueInNextSevenDays { get; init; }
    public long LowStockTitles { get; init; }
    public IReadOnlyList<DashboardTransactionRowViewModel> RecentTransactions { get; init; } = [];
    public IReadOnlyList<MostLikedBookRowViewModel> MostLiked { get; init; } = [];
    public IReadOnlyList<MostBorrowedBookRowViewModel> MostBorrowed { get; init; } = [];
    public IReadOnlyList<MostViewedBookRowViewModel> MostViewed { get; init; } = [];
}

public sealed class DashboardTransactionRowViewModel
{
    public int BorrowID { get; init; }
    public DateTime EventTime { get; init; }
    public string Action { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Borrower { get; init; } = string.Empty;
}

public sealed class MostLikedBookRowViewModel { public string BookID { get; init; } = string.Empty; public string Title { get; init; } = string.Empty; public int Likes { get; init; } }
public sealed class MostBorrowedBookRowViewModel { public string BookID { get; init; } = string.Empty; public string Title { get; init; } = string.Empty; public int BorrowCount { get; init; } }
public sealed class MostViewedBookRowViewModel { public string BookID { get; init; } = string.Empty; public string Title { get; init; } = string.Empty; public int Views { get; init; } }
