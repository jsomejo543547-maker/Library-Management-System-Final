namespace Library_Management_System_v0._1.Services;

/// <summary>Expected authentication outcome; database failures still raise exceptions.</summary>
public sealed record AuthenticationResult(bool Succeeded, AuthenticatedAccount? Account)
{
    public static AuthenticationResult InvalidCredentials { get; } = new(false, null);

    public static AuthenticationResult Success(AuthenticatedAccount account) =>
        new(true, account);
}