using Microsoft.AspNetCore.Mvc;

namespace MessagesApi.Controllers;

[ApiController]
[Route("api/test-errors")]
public class ErrorTestController : ControllerBase
{
    [HttpGet("unhandled")]
    public IActionResult Unhandled()
    {
        throw new InvalidOperationException("Тестовий необроблений виняток");
    }

    [HttpGet("not-found")]
    public IActionResult NotFoundError()
    {
        throw new KeyNotFoundException("Тестовий виняток: ресурс не знайдено");
    }

    [HttpGet("unauthorized")]
    public IActionResult UnauthorizedError()
    {
        throw new UnauthorizedAccessException("Тестовий виняток: немає доступу");
    }
}
