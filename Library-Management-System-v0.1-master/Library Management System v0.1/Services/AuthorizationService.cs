using Library_Management_System_v0._1.Security;

namespace Library_Management_System_v0._1.Services;

/// <summary>Checks the verified session and the account's current active database role.</summary>
public sealed class AuthorizationService(UserSession session, IAccountRepository accounts) : IAuthorizationService
{
    public async Task<AuthenticatedAccount> RequireStaffAsync(CancellationToken token)
    {
        var account = await RequireAccountAsync(token);
        if (account.Role is not ("Librarian" or "Admin")) throw Denied();
        return account;
    }

    public async Task RequireStudentAsync(int studentId, CancellationToken token)
    {
        var account = await RequireAccountAsync(token);
        if (account.Role != "Student" || studentId != account.UserID) throw Denied();
    }

    public async Task RequireAuthenticatedAsync(CancellationToken token) => _ = await RequireAccountAsync(token);

    private async Task<AuthenticatedAccount> RequireAccountAsync(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var expected = session.Account;
        if (expected is null) throw Denied();
        var current = await accounts.FindActiveByIdAsync(expected.UserID, token);
        if (!ReferenceEquals(session.Account, expected) || current is null ||
            !string.Equals(current.Role, expected.Role, StringComparison.OrdinalIgnoreCase)) throw Denied();
        return expected;
    }

    private static UnauthorizedAccessException Denied() => new("Your session is no longer authorized for this operation. Sign in again.");
}
