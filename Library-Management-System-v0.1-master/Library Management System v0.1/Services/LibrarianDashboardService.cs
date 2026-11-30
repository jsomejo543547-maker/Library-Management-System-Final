using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Services;

public sealed class LibrarianDashboardService(ILibrarianDashboardRepository dashboard, IAuthorizationService? authorization = null) : ILibrarianDashboardService
{
    private readonly IAuthorizationService access = authorization ?? DeniedAuthorization.Instance;
    public async Task<LibrarianDashboardViewModel> LoadAsync(CancellationToken cancellationToken)
    {
        await access.RequireStaffAsync(cancellationToken);
        var data = await dashboard.GetSnapshotAsync(cancellationToken);
        return new LibrarianDashboardViewModel
        {
            TotalBookCopies = data.TotalBookCopies,
            AvailableCopies = data.AvailableCopies,
            OutstandingLoans = data.OutstandingLoans,
            ActiveAccounts = data.ActiveAccounts,
            OverdueLoans = data.OverdueLoans,
            DueInNextSevenDays = data.DueInNextSevenDays,
            LowStockTitles = data.LowStockTitles,
            RecentTransactions = data.RecentTransactions.Select(row => new DashboardTransactionRowViewModel
            {
                BorrowID = row.BorrowID, EventTime = row.EventTime, Action = row.Action, Title = row.Title, Borrower = row.Borrower
            }).ToList(),
            MostLiked = data.MostLiked.Select(value => new MostLikedBookRowViewModel { BookID = value.BookID, Title = value.Title, Likes = value.Value }).ToList(),
            MostBorrowed = data.MostBorrowed.Select(value => new MostBorrowedBookRowViewModel { BookID = value.BookID, Title = value.Title, BorrowCount = value.Value }).ToList(),
            MostViewed = data.MostViewed.Select(value => new MostViewedBookRowViewModel { BookID = value.BookID, Title = value.Title, Views = value.Value }).ToList()
        };
    }
}
