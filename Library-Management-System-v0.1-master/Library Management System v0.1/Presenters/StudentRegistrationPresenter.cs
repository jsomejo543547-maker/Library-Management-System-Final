namespace Library_Management_System_v0._1.Presenters;

public sealed class StudentRegistrationPresenter(
    IStudentRegistrationView view, IStudentRegistrationService registration)
{
    public async Task RegisterAsync(StudentRegistration account, CancellationToken cancellationToken)
    {
        try
        {
            if (!await registration.RegisterAsync(account, cancellationToken))
            {
                view.ShowUsernameExists();
                return;
            }

            LibraryChanges.Publish(LibraryData.Students);
            view.ShowRegistrationSuccess();
            view.CloseAfterRegistration();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception exception) { view.ShowRegistrationError(exception); }
    }
}
