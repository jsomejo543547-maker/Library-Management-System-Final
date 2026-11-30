namespace Library_Management_System_v0._1.Views;

/// <summary>UI boundary for the login screen.</summary>
public interface ILoginView
{
    string Username { get; }
    string Password { get; }

    void SetValidationMessage(string message);
    void ShowMissingCredentials();
    void ShowInvalidCredentials();
    void ShowAuthenticationError(Exception exception);
    void ClearPassword();
    void OpenDashboard(AuthenticatedAccount account);
}