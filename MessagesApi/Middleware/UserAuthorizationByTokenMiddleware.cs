using System.Security.Claims;
using MessagesApi.Services;

namespace MessagesApi.Middleware;

public class UserAuthorizationByTokenMiddleware
{
    private readonly RequestDelegate _next;
    private readonly TokenService _tokens;

    public UserAuthorizationByTokenMiddleware(
        RequestDelegate next, TokenService tokens)
    {
        _next = next;
        _tokens = tokens;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var token = GetBearerToken(context.Request);
        var email = token == null ? null : _tokens.GetEmail(token);

        if (email != null)
        {
            var identity = new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.Email, email) },
                authenticationType: "Token");
            context.User = new ClaimsPrincipal(identity);
        }

        await _next(context);
    }

    private static string? GetBearerToken(HttpRequest request)
    {
        const string prefix = "Bearer ";
        var header = request.Headers.Authorization.ToString();
        if (!header.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }
        return header[prefix.Length..].Trim();
    }
}
