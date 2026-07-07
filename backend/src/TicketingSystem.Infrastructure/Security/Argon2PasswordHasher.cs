using System.Security.Cryptography;
using Konscious.Security.Cryptography;
using TicketingSystem.Application.Abstractions;

namespace TicketingSystem.Infrastructure.Security;

/// <summary>
/// Encodes hashes as "{iterations}.{memoryKb}.{parallelism}.{saltBase64}.{hashBase64}" so
/// parameters can be tuned over time without breaking verification of older hashes.
/// </summary>
public class Argon2PasswordHasher : IPasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 4;
    private const int MemoryKb = 65536; // 64 MB
    private const int Parallelism = 2;

    public string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = ComputeHash(password, salt, Iterations, MemoryKb, Parallelism);
        return $"{Iterations}.{MemoryKb}.{Parallelism}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public bool Verify(string password, string encodedHash)
    {
        var parts = encodedHash.Split('.');
        if (parts.Length != 5)
            return false;

        var iterations = int.Parse(parts[0]);
        var memoryKb = int.Parse(parts[1]);
        var parallelism = int.Parse(parts[2]);
        var salt = Convert.FromBase64String(parts[3]);
        var expectedHash = Convert.FromBase64String(parts[4]);

        var actualHash = ComputeHash(password, salt, iterations, memoryKb, parallelism);
        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }

    private static byte[] ComputeHash(string password, byte[] salt, int iterations, int memoryKb, int parallelism)
    {
        using var argon2 = new Argon2id(System.Text.Encoding.UTF8.GetBytes(password))
        {
            Salt = salt,
            DegreeOfParallelism = parallelism,
            Iterations = iterations,
            MemorySize = memoryKb
        };
        return argon2.GetBytes(HashSize);
    }
}
