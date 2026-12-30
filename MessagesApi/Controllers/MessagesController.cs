using FluentValidation;
using MessagesApi.Models;
using MessagesApi.Services;
using MessagesApi.Validators;
using Microsoft.AspNetCore.Mvc;

namespace MessagesApi.Controllers;

[ApiController]
[Route("api/messages")]
[Produces("application/json")]
public class MessagesController : ControllerBase
{
    private readonly MessageStore _store;
    private readonly IValidator<NewMessageRequest> _validator;

    public MessagesController(MessageStore store, IValidator<NewMessageRequest> validator)
    {
        _store = store;
        _validator = validator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Message>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Message>> GetAll()
    {
        return Ok(_store.GetAll());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Message), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public ActionResult<Message> GetById([FromRoute] int id)
    {
        var message = _store.GetById(id);
        if (message == null)
        {
            return NotFound(new ErrorResponse
            {
                Error = $"Повідомлення з id={id} не знайдено"
            });
        }
        return Ok(message);
    }

    [HttpGet("by-sender")]
    [ProducesResponseType(typeof(IEnumerable<Message>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<IEnumerable<Message>> GetBySender(
        [FromQuery] string address)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            return BadRequest(new ErrorResponse
            {
                Error = "Параметр address є обов'язковим"
            });
        }
        return Ok(_store.GetBySender(address));
    }

    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(Message), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
    public ActionResult<Message> Create([FromBody] NewMessageRequest request)
    {
        var validation = _validator.Validate(request);
        if (!validation.IsValid)
        {
            return ValidationProblem(validation.ToProblemDetails());
        }

        var message = _store.Add(
            SenderStore.Normalize(request.From), request.Text.Trim());
        return CreatedAtAction(nameof(GetById), new { id = message.Id }, message);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public IActionResult Delete([FromRoute] int id)
    {
        if (!_store.Delete(id))
        {
            return NotFound(new ErrorResponse
            {
                Error = $"Повідомлення з id={id} не знайдено"
            });
        }
        return NoContent();
    }
}
