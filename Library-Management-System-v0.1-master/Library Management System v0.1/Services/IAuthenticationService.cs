namespace Library_Management_System_v0._1.Services;

/// <summary>Application use case for signing in.</summary>
public interface IAuthenticationService
{
    Task<AuthenticationResult> AuthenticateAsync(
        string username,
        string password,
        CancellationToken cancellationToken);
}