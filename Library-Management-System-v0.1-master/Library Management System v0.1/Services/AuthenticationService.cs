namespace Library_Management_System_v0._1.Services;

/// <summary>Verifies credentials and upgrades old hashes after successful verification.</summary>
public sealed class AuthenticationService(IAccountRepository accounts, Security.UserSession? session = null) : IAuthenticationService
{
    public async Task<AuthenticationResult> AuthenticateAsync(
        string username,
        string password,
        CancellationToken cancellationToken)
    {
        session?.End();
        if (string.IsNullOrWhiteSpace(username) || username.Trim().Length > 100 || string.IsNullOrWhiteSpace(password) || password.Length > 32767)
            return Rejected();
        username = username.Trim();
        AccountCredential? stored = await accounts.FindActiveByUsernameAsync(username, cancellationToken);
        if (stored is null)
            return Rejected();

        bool verified = await Task.Run(
            () => PasswordSecurity.Verify(password, stored.PasswordHash),
            cancellationToken);
        if (!verified)
            return Rejected();

        if (PasswordSecurity.NeedsUpgrade(stored.PasswordHash))
        {
            string upgradedHash = await PasswordSecurity.HashAsync(password, cancellationToken);
            bool upgraded = await accounts.TryUpgradePasswordHashAsync(
                stored.UserID,
                stored.PasswordHash,
                upgradedHash,
                cancellationToken);
            if (!upgraded)
                return Rejected();
        }

        string? role = new[] { "Student", "Librarian", "Admin" }
            .FirstOrDefault(value => value.Equals(stored.Role, StringComparison.OrdinalIgnoreCase));
        if (role is null) return Rejected();
        var account = new AuthenticatedAccount(stored.UserID, stored.FullName, role);
        session?.Begin(account);
        ApplicationDiagnostics.Record("Authentication succeeded");
        return AuthenticationResult.Success(account);
    }
    private static AuthenticationResult Rejected()
    {
        ApplicationDiagnostics.Record("Authentication rejected");
        return AuthenticationResult.InvalidCredentials;
    }
}
