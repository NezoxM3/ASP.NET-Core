using System.Security.Cryptography;
using System.Text;
using MessagesApi.Models;

namespace MessagesApi.Services;

public class SenderStore
{
    private const int Iterations = 100_000;

    private readonly Dictionary<string, Sender> _senders = new();
    private readonly object _lock = new();

    public static string Normalize(string email)
    {
        return email.Trim().ToLowerInvariant();
    }

    public bool Register(string email, string password)
    {
        var key = Normalize(email);
        var salt = RandomNumberGenerator.GetBytes(16);

        lock (_lock)
        {
            if (_senders.ContainsKey(key))
            {
                return false;
            }

            _senders[key] = new Sender
            {
                Email = key,
                PasswordSalt = salt,
                PasswordHash = Hash(password, salt)
            };
            return true;
        }
    }

    public bool Validate(string email, string password)
    {
        Sender? sender;
        lock (_lock)
        {
            _senders.TryGetValue(Normalize(email), out sender);
        }

        if (sender == null)
        {
            return false;
        }

        var hash = Hash(password, sender.PasswordSalt);
        return CryptographicOperations.FixedTimeEquals(hash, sender.PasswordHash);
    }

    private static byte[] Hash(string password, byte[] salt)
    {
        return Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password), salt, Iterations,
            HashAlgorithmName.SHA256, 32);
    }
}
