namespace Library_Management_System_v0._1.Domain;

/// <summary>Safe account details used after a successful sign in.</summary>
public sealed record AuthenticatedAccount(int UserID, string FullName, string Role);