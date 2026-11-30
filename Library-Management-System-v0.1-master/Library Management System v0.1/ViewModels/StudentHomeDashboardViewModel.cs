namespace Library_Management_System_v0._1.ViewModels;

public sealed class StudentHomeDashboardViewModel
{
    public IReadOnlyList<BorrowedBookRowViewModel> Loans { get; init; } = Array.Empty<BorrowedBookRowViewModel>();
    public IReadOnlyList<BookCatalogItemViewModel> RecentlyLiked { get; init; } = Array.Empty<BookCatalogItemViewModel>();
    public long LikedBooks { get; init; }
    public int CurrentlyBorrowed => Loans.Count;
    public DateTime Today { get; init; }
    public int DueSoon => Loans.Count(loan => DashboardLoanTiming.IsDueSoon(loan.DueDate, Today));
    public int Overdue => Loans.Count(loan => DashboardLoanTiming.IsOverdue(loan.DueDate, Today));
    public BorrowedBookRowViewModel? NextLoan => Loans.Where(loan => loan.DueDate != default).OrderBy(loan => loan.DueDate).ThenBy(loan => loan.BorrowID).FirstOrDefault();
}

/// <summary>Presentation calculations only; matches MyBorrowedBooksForm's existing two-day window.</summary>
public static class DashboardLoanTiming
{
    public const int DueSoonDays = 2;
    public static bool IsOverdue(DateTime due, DateTime today) => due != default && due.Date < today.Date;
    public static bool IsDueSoon(DateTime due, DateTime today) => due != default && due.Date >= today.Date && due.Date <= today.Date.AddDays(DueSoonDays);
    public static int Progress(DateTime borrowed, DateTime due, DateTime today)
    {
        if (borrowed == default || due == default || due.Date <= borrowed.Date) return 0;
        return (int)Math.Clamp(Math.Round(100D * (today.Date - borrowed.Date).TotalDays / (due.Date - borrowed.Date).TotalDays), 0D, 100D);
    }
}
