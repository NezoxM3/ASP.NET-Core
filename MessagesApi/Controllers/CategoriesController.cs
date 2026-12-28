using MessagesApi.Models;
using MessagesApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace MessagesApi.Controllers;

[ApiController]
[Route("api/categories")]
[Produces("application/json")]
public class CategoriesController : ControllerBase
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

    private const long MaxImageSize = 5 * 1024 * 1024;

    private readonly ICategoryService _service;

    public CategoriesController(ICategoryService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<Category>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<Category>>> GetPage(
        [FromQuery] int page = 1,
        [FromQuery] string sort = "asc",
        [FromQuery] string? search = null)
    {
        var descending = string.Equals(sort, "desc", StringComparison.OrdinalIgnoreCase);
        return Ok(await _service.GetPageAsync(page, descending, search));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Category), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Category>> GetById([FromRoute] int id)
    {
        var category = await _service.GetByIdAsync(id);
        if (category == null)
        {
            return NotFound(new ErrorResponse
            {
                Error = $"Категорію з id={id} не знайдено"
            });
        }
        return Ok(category);
    }

    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(Category), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Category>> Create([FromBody] CategoryRequest request)
    {
        var category = await _service.CreateAsync(request.Name);
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
    }

    [HttpPut("{id:int}")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(Category), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Category>> Update(
        [FromRoute] int id, [FromBody] CategoryRequest request)
    {
        var category = await _service.UpdateAsync(id, request.Name);
        if (category == null)
        {
            return NotFound(new ErrorResponse
            {
                Error = $"Категорію з id={id} не знайдено"
            });
        }
        return Ok(category);
    }

    [HttpPost("{id:int}/image")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(Category), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Category>> SetImage(
        [FromRoute] int id, [FromForm] IFormFile? file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new ErrorResponse { Error = "Оберіть файл зображення" });
        }

        if (file.Length > MaxImageSize)
        {
            return BadRequest(new ErrorResponse { Error = "Файл завеликий: максимум 5 МБ" });
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            return BadRequest(new ErrorResponse
            {
                Error = "Дозволені формати: JPG, PNG, GIF, WEBP"
            });
        }

        await using var stream = file.OpenReadStream();
        var category = await _service.SetImageAsync(id, stream, file.FileName);
        if (category == null)
        {
            return NotFound(new ErrorResponse
            {
                Error = $"Категорію з id={id} не знайдено"
            });
        }
        return Ok(category);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        if (!await _service.DeleteAsync(id))
        {
            return NotFound(new ErrorResponse
            {
                Error = $"Категорію з id={id} не знайдено"
            });
        }
        return NoContent();
    }
}
