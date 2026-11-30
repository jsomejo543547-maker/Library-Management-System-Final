using System.Globalization;
using System.Security.Cryptography;

namespace Library_Management_System_v0._1.Services;

/// <summary>Password hashing helpers shared by account workflows.</summary>
internal static class PasswordSecurity
{
    private const int Iterations = 600_000;
    private const string Format = "PBKDF2-SHA256";

    internal static Task<string> HashAsync(string password, CancellationToken token) => Task.Run(() =>
    {
        token.ThrowIfCancellationRequested();
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
        try { return $"{Format}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(key)}"; }
        finally { CryptographicOperations.ZeroMemory(key); }
    }, token);

    internal static bool Verify(string password, string? encoded)
    {
        if (string.IsNullOrEmpty(encoded) || encoded.Length > 255) return false;
        string[] parts = encoded.Split('$');
        if (parts.Length != 4 || parts[0] != Format ||
            !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int iterations) ||
            iterations < 1 || iterations > 2_000_000) return false;
        try
        {
            byte[] salt = Convert.FromBase64String(parts[2]);
            byte[] expected = Convert.FromBase64String(parts[3]);
            if (salt.Length < 16 || salt.Length > 64 || expected.Length != 32) return false;
            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, 32);
            try { return CryptographicOperations.FixedTimeEquals(actual, expected); }
            finally { CryptographicOperations.ZeroMemory(actual); CryptographicOperations.ZeroMemory(expected); }
        }
        catch (FormatException) { return false; }
    }

    internal static bool NeedsUpgrade(string? encoded)
    {
        if (string.IsNullOrEmpty(encoded)) return false;
        string[] parts = encoded.Split('$');
        return parts.Length == 4 &&
            int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int iterations) &&
            iterations < Iterations;
    }
}