using FluentValidation;
using MessagesApi.Models;
using MessagesApi.Services;
using MessagesApi.Validators;
using Microsoft.AspNetCore.Mvc;

namespace MessagesApi.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly SenderStore _senders;
    private readonly TokenService _tokens;
    private readonly IValidator<AuthRequest> _validator;

    public AuthController(
        SenderStore senders, TokenService tokens, IValidator<AuthRequest> validator)
    {
        _senders = senders;
        _tokens = tokens;
        _validator = validator;
    }

    [HttpPost("register")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public ActionResult<AuthResponse> Register([FromBody] AuthRequest request)
    {
        var validation = _validator.Validate(request);
        if (!validation.IsValid)
        {
            return ValidationProblem(validation.ToProblemDetails());
        }

        if (!_senders.Register(request.Email, request.Password))
        {
            return Conflict(new ErrorResponse
            {
                Error = "Відправник з такою поштою вже існує"
            });
        }

        var email = SenderStore.Normalize(request.Email);
        return Ok(new AuthResponse { Email = email, Token = _tokens.Issue(email) });
    }

    [HttpPost("token")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public ActionResult<AuthResponse> GetToken([FromBody] AuthRequest request)
    {
        var validation = _validator.Validate(request);
        if (!validation.IsValid)
        {
            return ValidationProblem(validation.ToProblemDetails());
        }

        if (!_senders.Validate(request.Email, request.Password))
        {
            return Unauthorized(new ErrorResponse
            {
                Error = "Неправильна пошта або пароль"
            });
        }

        var email = SenderStore.Normalize(request.Email);
        return Ok(new AuthResponse { Email = email, Token = _tokens.Issue(email) });
    }
}
