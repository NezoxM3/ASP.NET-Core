using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;

namespace MessagesApi.Validators;

public static class ValidationResultExtensions
{
    /// <summary>Перетворює помилки FluentValidation на стандартну відповідь 400 (як у [ApiController]).</summary>
    public static ValidationProblemDetails ToProblemDetails(this ValidationResult result)
    {
        return new ValidationProblemDetails(result.ToDictionary())
        {
            Status = StatusCodes.Status400BadRequest
        };
    }
}
