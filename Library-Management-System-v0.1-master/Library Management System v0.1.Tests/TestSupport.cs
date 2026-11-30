using System.Reflection;
using Library_Management_System_v0._1.Domain;
using Library_Management_System_v0._1.Services;

namespace Library_Management_System_v0._1.Tests;

internal sealed class TestAccess(string role = "Librarian", int id = 37) : IAuthorizationService
{
    public Task<AuthenticatedAccount> RequireStaffAsync(CancellationToken token) => role is "Librarian" or "Admin"
        ? Task.FromResult(new AuthenticatedAccount(id, "Test staff", role))
        : Task.FromException<AuthenticatedAccount>(new UnauthorizedAccessException());
    public Task RequireStudentAsync(int studentId, CancellationToken token) => role == "Student" && studentId == id
        ? Task.CompletedTask : Task.FromException(new UnauthorizedAccessException());
    public Task RequireAuthenticatedAsync(CancellationToken token) => Task.CompletedTask;
}

public class RepositoryDouble<T> : DispatchProxy where T : class
{
    public Func<string, object?[], object?>? Handler;
    public int Calls;
    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        Calls++;
        return Handler is null ? throw new InvalidOperationException("An unauthorized repository call was attempted.") : Handler(targetMethod!.Name, args ?? []);
    }
    internal static T Create(Func<string, object?[], object?>? handler = null)
    {
        var proxy = Create<T, RepositoryDouble<T>>();
        ((RepositoryDouble<T>)(object)proxy).Handler = handler;
        return proxy;
    }
}
