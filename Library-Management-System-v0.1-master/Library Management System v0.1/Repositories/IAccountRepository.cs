namespace Library_Management_System_v0._1.Repositories;

/// <summary>Persistence operations needed by account authentication.</summary>
public interface IAccountRepository
{
    Task<AuthenticatedAccount?> FindActiveByIdAsync(int userId, CancellationToken cancellationToken);
    Task<AccountCredential?> FindActiveByUsernameAsync(string username, CancellationToken cancellationToken);

    Task<bool> TryUpgradePasswordHashAsync(
        int userId,
        string oldHash,
        string newHash,
        CancellationToken cancellationToken);
}
