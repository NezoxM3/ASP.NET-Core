using FluentValidation;
using MessagesApi.Models;

namespace MessagesApi.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            await HandleAsync(context, ex);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception ex)
    {
        var error = new ApiError { TraceId = context.TraceIdentifier };

        switch (ex)
        {
            case ValidationException validation:
                error.StatusCode = StatusCodes.Status400BadRequest;
                error.Message = "Помилка валідації";
                error.Errors = validation.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
                _logger.LogWarning("Помилка валідації: {Path}", context.Request.Path);
                break;

            case BadHttpRequestException badRequest:
                error.StatusCode = badRequest.StatusCode;
                error.Message = "Некоректний запит";
                _logger.LogWarning(ex, "Некоректний запит: {Path}", context.Request.Path);
                break;

            case KeyNotFoundException:
                error.StatusCode = StatusCodes.Status404NotFound;
                error.Message = "Ресурс не знайдено";
                _logger.LogWarning(ex, "Не знайдено: {Path}", context.Request.Path);
                break;

            case UnauthorizedAccessException:
                error.StatusCode = StatusCodes.Status401Unauthorized;
                error.Message = "Потрібна авторизація";
                _logger.LogWarning(ex, "Немає доступу: {Path}", context.Request.Path);
                break;

            default:
                error.StatusCode = StatusCodes.Status500InternalServerError;
                error.Message = "Внутрішня помилка сервера";
                _logger.LogError(ex, "Необроблений виняток: {Path}", context.Request.Path);
                break;
        }

        context.Response.Clear();
        context.Response.StatusCode = error.StatusCode;
        await context.Response.WriteAsJsonAsync(error);
    }
}
