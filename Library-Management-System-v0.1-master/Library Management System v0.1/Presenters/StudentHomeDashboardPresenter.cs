namespace Library_Management_System_v0._1.Presenters;
public sealed class StudentHomeDashboardPresenter(IStudentHomeDashboardView view, IStudentHomeDashboardService service)
{
    public async Task LoadAsync(CancellationToken token) => view.ShowDashboard(await service.LoadAsync(view.StudentId, DateTime.Today, token));
}
