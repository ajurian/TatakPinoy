using System.Security.Cryptography;
using System.Text;

namespace TatakPinoy.Rules;

/// <summary>
/// Hashes and verifies passwords with PBKDF2-SHA256 and a random per-user salt (FR-03, NFR-04).
/// The iteration count is not stored, so changing it invalidates every hash: rebuild the
/// database from the seed script (ADR-0006).
/// </summary>
public static class PasswordHasher
{
    private const int Iterations = 600_000;
    private const int SaltBytes = 16;
    private const int HashBytes = 32;

    public static HashedPassword Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltBytes);
        return new HashedPassword(Derive(password, salt), salt);
    }

    public static bool Verify(string password, HashedPassword stored)
    {
        if (stored.Hash.Length != HashBytes || stored.Salt.Length != SaltBytes)
            return false;

        return CryptographicOperations.FixedTimeEquals(Derive(password, stored.Salt), stored.Hash);
    }

    private static byte[] Derive(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), salt, Iterations,
            HashAlgorithmName.SHA256, HashBytes);
}
