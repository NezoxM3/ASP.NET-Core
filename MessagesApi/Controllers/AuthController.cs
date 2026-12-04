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

    public AuthController(SenderStore senders, TokenService tokens)
    {
        _senders = senders;
        _tokens = tokens;
    }

    [HttpPost("register")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status409Conflict)]
    public ActionResult<AuthResponse> Register([FromBody] AuthRequest request)
    {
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