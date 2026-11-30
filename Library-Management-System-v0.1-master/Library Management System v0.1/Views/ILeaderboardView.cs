using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Views;

public interface ILeaderboardView
{
    void BindMostLiked(IReadOnlyList<LeaderboardRowViewModel> rows);
    void BindMostBorrowed(IReadOnlyList<LeaderboardRowViewModel> rows);
    void BindMostViewed(IReadOnlyList<LeaderboardRowViewModel> rows);
}
