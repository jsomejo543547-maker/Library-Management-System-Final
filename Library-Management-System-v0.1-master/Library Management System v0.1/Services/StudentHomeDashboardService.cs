using Library_Management_System_v0._1.ViewModels;
namespace Library_Management_System_v0._1.Services;

public sealed class StudentHomeDashboardService(IMyBorrowedBooksService borrowedBooks, IStudentHomeLikesRepository likes, IAuthorizationService? authorization = null) : IStudentHomeDashboardService
{
    private readonly IAuthorizationService access = authorization ?? DeniedAuthorization.Instance;
    public async Task<StudentHomeDashboardViewModel> LoadAsync(int studentId, DateTime today, CancellationToken token)
    {
        await access.RequireStudentAsync(studentId, token);
        if (studentId <= 0) throw new ArgumentOutOfRangeException(nameof(studentId));
        var loansTask = borrowedBooks.GetActiveBorrowingsAsync(studentId, token);
        var likesTask = likes.ReadAsync(studentId, token);
        await Task.WhenAll(loansTask, likesTask);
        return new StudentHomeDashboardViewModel { Today = today.Date, Loans = await loansTask,
            LikedBooks = (await likesTask).Count, RecentlyLiked = (await likesTask).Recent };
    }
}
