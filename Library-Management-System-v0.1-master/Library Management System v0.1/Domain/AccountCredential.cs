namespace Library_Management_System_v0._1.Domain;

/// <summary>Stored authentication data returned by the account repository.</summary>
public sealed record AccountCredential(int UserID, string FullName, string Role, string PasswordHash);