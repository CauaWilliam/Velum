using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;
using Velum.Domain.Interfaces;

namespace Velum.Infra.Identity;

public class Argon2Hasher : IPasswordHasher
{
    private const int SaltSize = 16;
    private const int KeySize = 32;

    public string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
        {
            Salt = salt,
            DegreeOfParallelism = 8,
            MemorySize = 65536,
            Iterations = 4
        };
        var hash = argon2.GetBytes(KeySize);
        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public bool VerifyHashedPassword(string password, string passwordHash)
    {
        var parts = passwordHash.Split('.');
        if (parts.Length != 2) return false;

        var salt = Convert.FromBase64String(parts[0]);
        var expectedHash = Convert.FromBase64String(parts[1]);

        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
        {
            Salt = salt,
            DegreeOfParallelism = 8,
            MemorySize = 65536,
            Iterations = 4
        };
        
        var actualHash = argon2.GetBytes(KeySize);
        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }
}