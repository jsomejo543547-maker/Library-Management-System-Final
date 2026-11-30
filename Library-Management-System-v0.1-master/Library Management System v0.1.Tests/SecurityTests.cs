using System.Security.Cryptography;
using Library_Management_System_v0._1.Domain;
using Library_Management_System_v0._1.Helpers;
using Library_Management_System_v0._1.Repositories;
using Library_Management_System_v0._1.Security;
using Library_Management_System_v0._1.Services;
using Xunit;

namespace Library_Management_System_v0._1.Tests;

public sealed class SecurityTests
{
    private static readonly string Password = Convert.ToBase64String(RandomNumberGenerator.GetBytes(24));
    private static readonly Lazy<Task<string>> Hash = new(() => PasswordSecurity.HashAsync(Password, TestContext.Current.CancellationToken));

    [Fact]
    public async Task Password_hash_is_salted_and_verifies_only_the_correct_password()
    {
        string first = await Hash.Value, second = await PasswordSecurity.HashAsync(Password, TestContext.Current.CancellationToken);
        Assert.True(first != second);
        Assert.True(PasswordSecurity.Verify(Password, first));
        Assert.False(PasswordSecurity.Verify(Convert.ToBase64String(RandomNumberGenerator.GetBytes(24)), first));
        Assert.False(PasswordSecurity.NeedsUpgrade(first));
    }

    [Theory]
    [InlineData(null)] [InlineData("")] [InlineData("malformed")]
    [InlineData("PBKDF2-SHA256$0$invalid$invalid")]
    [InlineData("PBKDF2-SHA256$2000001$invalid$invalid")]
    public void Invalid_hash_formats_are_rejected_without_crashing(string? encoded) => Assert.False(PasswordSecurity.Verify(Password, encoded));

    [Theory]
    [InlineData("Student")] [InlineData("Librarian")] [InlineData("Admin")] [InlineData("admin")]
    public async Task Verified_login_establishes_only_a_supported_canonical_role(string role)
    {
        var repository = new AccountDouble(await Hash.Value, role);
        var session = new UserSession();
        var result = await new AuthenticationService(repository, session).AuthenticateAsync("  test-account  ", Password, TestContext.Current.CancellationToken);
        Assert.True(result.Succeeded);
        Assert.True(ReferenceEquals(result.Account, session.Account));
        Assert.Contains(session.Account!.Role, new[] { "Student", "Librarian", "Admin" });
        Assert.Equal("test-account", repository.Username);
    }

    [Fact]
    public async Task Failed_login_clears_an_existing_session_and_does_not_upgrade()
    {
        var repository = new AccountDouble(await Hash.Value, "Student");
        var session = new UserSession(); session.Begin(new(71, "Test", "Student"));
        var result = await new AuthenticationService(repository, session).AuthenticateAsync("test-account", "incorrect-test-input", TestContext.Current.CancellationToken);
        Assert.False(result.Succeeded); Assert.Null(session.Account); Assert.False(repository.Upgraded);
    }

    [Fact]
    public async Task Unknown_account_and_unsupported_role_cannot_establish_a_session()
    {
        var session = new UserSession(); var repository = new AccountDouble(await Hash.Value, "Unsupported");
        Assert.False((await new AuthenticationService(repository, session).AuthenticateAsync("test-account", Password, TestContext.Current.CancellationToken)).Succeeded);
        Assert.Null(session.Account); repository.Exists = false;
        Assert.False((await new AuthenticationService(repository, session).AuthenticateAsync("test-account", Password, TestContext.Current.CancellationToken)).Succeeded);
    }

    [Fact]
    public async Task Existing_weak_iteration_hashes_are_verified_then_upgraded_compatibly()
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        string legacy = $"PBKDF2-SHA256$1${Convert.ToBase64String(salt)}${Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(Password,salt,1,HashAlgorithmName.SHA256,32))}";
        var repository = new AccountDouble(legacy, "Student");
        Assert.True((await new AuthenticationService(repository).AuthenticateAsync("test-account", Password, TestContext.Current.CancellationToken)).Succeeded);
        Assert.True(repository.Upgraded && PasswordSecurity.Verify(Password, repository.Replacement));
        Assert.False(PasswordSecurity.NeedsUpgrade(repository.Replacement));
    }

    [Theory]
    [InlineData("Librarian")] [InlineData("Admin")]
    public async Task Staff_authorization_rechecks_the_active_database_identity(string role)
    {
        var session = new UserSession(); session.Begin(new(37, "Test", role));
        var repository = new AccountDouble("", role);
        Assert.Equal(37, (await new AuthorizationService(session, repository).RequireStaffAsync(TestContext.Current.CancellationToken)).UserID);
        repository.Exists = false;
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => new AuthorizationService(session, repository).RequireStaffAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Student_cannot_use_staff_access_or_read_another_student()
    {
        var session = new UserSession(); session.Begin(new(37, "Test", "Student")); var access = new AuthorizationService(session, new AccountDouble("", "Student"));
        await access.RequireStudentAsync(37, TestContext.Current.CancellationToken);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => access.RequireStudentAsync(71, TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => access.RequireStaffAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Role_change_or_logout_during_a_check_is_rejected()
    {
        var session = new UserSession(); session.Begin(new(37, "Test", "Admin"));
        var repository = new AccountDouble("", "Student");
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => new AuthorizationService(session, repository).RequireStaffAsync(TestContext.Current.CancellationToken));
        var pending = new TaskCompletionSource<AuthenticatedAccount?>(); repository.Pending = pending.Task;
        Task check = new AuthorizationService(session, repository).RequireStaffAsync(TestContext.Current.CancellationToken);
        session.End(); pending.SetResult(new(37, "Test", "Admin"));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => check);
    }

    [Fact]
    public async Task Cancelled_authentication_and_access_checks_do_not_continue()
    {
        using var cts = new CancellationTokenSource(); cts.Cancel();
        var session = new UserSession(); session.Begin(new(37, "Test", "Student"));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => new AuthorizationService(session, new AccountDouble("", "Student")).RequireStudentAsync(37, cts.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => PasswordSecurity.HashAsync(Password, cts.Token));
    }

    [Fact]
    public void User_error_and_diagnostic_metadata_do_not_echo_exception_credentials()
    {
        string message = ApplicationDiagnostics.FailureMessage(new InvalidOperationException("Server=private;Password=" + Password), "Security verification");
        Assert.DoesNotContain(Password, message); Assert.DoesNotContain("Server=", message);
    }

    private sealed class AccountDouble(string hash, string role) : IAccountRepository
    {
        internal bool Exists = true, Upgraded;
        internal string? Replacement, Username;
        internal Task<AuthenticatedAccount?>? Pending;
        public Task<AccountCredential?> FindActiveByUsernameAsync(string username, CancellationToken token)
        { Username=username; return Task.FromResult(Exists ? new AccountCredential(37,"Test",role,hash) : null); }
        public Task<AuthenticatedAccount?> FindActiveByIdAsync(int id, CancellationToken token) => Pending ?? Task.FromResult(Exists ? new AuthenticatedAccount(id,"Test",role) : null);
        public Task<bool> TryUpgradePasswordHashAsync(int id, string oldHash, string newHash, CancellationToken token)
        { Upgraded=true; Replacement=newHash; return Task.FromResult(true); }
    }
}
