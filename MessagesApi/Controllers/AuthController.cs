using FluentValidation;
using MessagesApi.Models;
using MessagesApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace MessagesApi.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly SenderStore _senders;
    private readonly TokenService _tokens;
    private readonly IValidator<UserRegisterRequest> _registerValidator;
    private readonly IValidator<AuthRequest> _loginValidator;

    public AuthController(
        SenderStore senders,
        TokenService tokens,
        IValidator<UserRegisterRequest> registerValidator,
        IValidator<AuthRequest> loginValidator)
    {
        _senders = senders;
        _tokens = tokens;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
    }

    [HttpPost("register")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public ActionResult<AuthResponse> Register([FromBody] UserRegisterRequest request)
    {
        _registerValidator.ValidateAndThrow(request);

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
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public ActionResult<AuthResponse> GetToken([FromBody] AuthRequest request)
    {
        _loginValidator.ValidateAndThrow(request);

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
