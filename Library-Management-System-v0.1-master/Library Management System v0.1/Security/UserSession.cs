namespace Library_Management_System_v0._1.Security;

/// <summary>Only verified authentication establishes a session; logout invalidates pending checks.</summary>
public sealed class UserSession
{
    private AuthenticatedAccount? account;
    internal AuthenticatedAccount? Account => Volatile.Read(ref account);
    internal void Begin(AuthenticatedAccount value) => Interlocked.Exchange(ref account, value);
    public void End() => Interlocked.Exchange(ref account, null);
}
