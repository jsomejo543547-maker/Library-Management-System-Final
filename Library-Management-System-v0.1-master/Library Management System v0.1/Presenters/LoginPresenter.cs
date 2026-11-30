namespace Library_Management_System_v0._1.Presenters;

/// <summary>Coordinates login input, authentication, and view updates.</summary>
public sealed class LoginPresenter(ILoginView view, IAuthenticationService authentication)
{
    public async Task LoginAsync(CancellationToken cancellationToken)
    {
        string username = view.Username.Trim();
        string password = view.Password;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            view.SetValidationMessage("Enter your username and password.");
            view.ShowMissingCredentials();
            return;
        }

        view.SetValidationMessage(string.Empty);

        try
        {
            AuthenticationResult result = await authentication.AuthenticateAsync(
                username,
                password,
                cancellationToken);

            view.ClearPassword();
            if (!result.Succeeded || result.Account is null)
            {
                view.ShowInvalidCredentials();
                return;
            }

            view.OpenDashboard(result.Account);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            view.ShowAuthenticationError(exception);
        }
        finally
        {
            view.ClearPassword();
        }
    }
}