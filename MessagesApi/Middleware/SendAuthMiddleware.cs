using System.Text.Json;
using MessagesApi.Services;

namespace MessagesApi.Middleware;

public class SendAuthMiddleware
{
    private readonly RequestDelegate _next;
    private readonly TokenService _tokens;

    public SendAuthMiddleware(RequestDelegate next, TokenService tokens)
    {
        _next = next;
        _tokens = tokens;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!IsSendRoute(context.Request))
        {
            await _next(context);
            return;
        }

        var token = GetBearerToken(context.Request);
        var tokenEmail = token == null ? null : _tokens.GetEmail(token);
        if (tokenEmail == null)
        {
            await Reject(context, StatusCodes.Status401Unauthorized,
                "Потрібен дійсний токен у заголовку Authorization: Bearer <токен>");
            return;
        }

        string? from;
        try
        {
            from = await ReadFromAsync(context.Request);
        }
        catch (JsonException)
        {
            await Reject(context, StatusCodes.Status400BadRequest,
                "Тіло запиту має бути коректним JSON");
            return;
        }

        if (string.IsNullOrWhiteSpace(from))
        {
            await Reject(context, StatusCodes.Status400BadRequest,
                "Поле from є обов'язковим");
            return;
        }

        if (SenderStore.Normalize(from) != tokenEmail)
        {
            await Reject(context, StatusCodes.Status403Forbidden,
                "Поле from має збігатися з поштою, указаною при реєстрації");
            return;
        }

        await _next(context);
    }

    private static bool IsSendRoute(HttpRequest request)
    {
        var path = request.Path.Value?.TrimEnd('/');
        return HttpMethods.IsPost(request.Method)
               && string.Equals(path, "/api/messages",
                   StringComparison.OrdinalIgnoreCase);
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

    private static async Task<string?> ReadFromAsync(HttpRequest request)
    {
        request.EnableBuffering();
        using var doc = await JsonDocument.ParseAsync(request.Body);
        request.Body.Position = 0;

        if (doc.RootElement.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        foreach (var property in doc.RootElement.EnumerateObject())
        {
            if (property.NameEquals("from") ||
                string.Equals(property.Name, "from",
                    StringComparison.OrdinalIgnoreCase))
            {
                return property.Value.ValueKind == JsonValueKind.String
                    ? property.Value.GetString()
                    : null;
            }
        }
        return null;
    }

    private static async Task Reject(HttpContext context, int status, string error)
    {
        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(new { error });
    }
}
