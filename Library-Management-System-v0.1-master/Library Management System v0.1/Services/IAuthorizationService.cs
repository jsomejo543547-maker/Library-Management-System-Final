namespace Library_Management_System_v0._1.Services;

public interface IAuthorizationService
{
    Task<Domain.AuthenticatedAccount> RequireStaffAsync(CancellationToken token);
    Task RequireStudentAsync(int studentId, CancellationToken token);
    Task RequireAuthenticatedAsync(CancellationToken token);
}

// Existing constructors remain source-compatible, but an unconfigured service fails closed.
internal sealed class DeniedAuthorization : IAuthorizationService
{
    internal static readonly IAuthorizationService Instance = new DeniedAuthorization();
    private static UnauthorizedAccessException Denied() => new("Sign in with an authorized account before using this operation.");
    public Task<Domain.AuthenticatedAccount> RequireStaffAsync(CancellationToken token) => Task.FromException<Domain.AuthenticatedAccount>(Denied());
    public Task RequireStudentAsync(int studentId, CancellationToken token) => Task.FromException(Denied());
    public Task RequireAuthenticatedAsync(CancellationToken token) => Task.FromException(Denied());
}
