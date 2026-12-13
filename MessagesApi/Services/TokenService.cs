using System.Collections.Concurrent;
using System.Security.Cryptography;

namespace MessagesApi.Services;

public class TokenService
{
    private readonly ConcurrentDictionary<string, string> _tokens = new();

    public string Issue(string email)
    {
        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        _tokens[token] = email;
        return token;
    }

    public string? GetEmail(string token)
    {
        return _tokens.TryGetValue(token, out var email) ? email : null;
    }
}
