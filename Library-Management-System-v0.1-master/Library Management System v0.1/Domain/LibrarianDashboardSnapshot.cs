namespace Library_Management_System_v0._1.Domain;

public sealed class LibrarianDashboardSnapshot
{
    public long TotalBookCopies { get; init; }
    public long AvailableCopies { get; init; }
    public long OutstandingLoans { get; init; }
    public long ActiveAccounts { get; init; }
    public long OverdueLoans { get; init; }
    public long DueInNextSevenDays { get; init; }
    public long LowStockTitles { get; init; }
    public IReadOnlyList<DashboardTransaction> RecentTransactions { get; init; } = [];
    public IReadOnlyList<DashboardBookMetric> MostLiked { get; init; } = [];
    public IReadOnlyList<DashboardBookMetric> MostBorrowed { get; init; } = [];
    public IReadOnlyList<DashboardBookMetric> MostViewed { get; init; } = [];
}

public sealed record DashboardTransaction(int BorrowID, DateTime EventTime, string Action, string Title, string Borrower);
public sealed record DashboardBookMetric(string BookID, string Title, int Value);
