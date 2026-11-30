using Library_Management_System_v0._1.ViewModels;

namespace Library_Management_System_v0._1.Presenters;

public sealed class StudentManagementPresenter(IStudentManagementView view, IStudentManagementService students)
{
    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        try
        {
            IReadOnlyList<StudentListItemViewModel> result = await students.FindStudentsAsync(
                !view.ShowArchived, view.SearchTerm, cancellationToken);
            view.BindStudents(result);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            throw new InvalidOperationException("Unable to load students. Please try again or contact your administrator.", exception);
        }
    }

    public async Task<bool> AddAsync(string username, string fullName, string password, CancellationToken cancellationToken)
    {
        bool added = await students.AddAsync(username, fullName, password, cancellationToken);
        if (added) LibraryChanges.Publish(LibraryData.Students);
        return added;
    }

    public async Task<bool> UpdateAsync(int userId, string username, string fullName, string? password, CancellationToken cancellationToken)
    {
        bool updated = await students.UpdateAsync(userId, username, fullName, password, cancellationToken);
        if (updated) LibraryChanges.Publish(LibraryData.Students);
        return updated;
    }

    public async Task SetActiveAsync(int actorId, int userId, bool active, CancellationToken cancellationToken)
    {
        await students.SetActiveAsync(actorId, userId, active, cancellationToken);
        LibraryChanges.Publish(LibraryData.Students);
    }
}
