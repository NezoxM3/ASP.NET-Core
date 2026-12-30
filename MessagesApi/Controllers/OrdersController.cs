using AutoMapper;
using FluentValidation;
using MessagesApi.Models;
using MessagesApi.Services;
using MessagesApi.Validators;
using Microsoft.AspNetCore.Mvc;

namespace MessagesApi.Controllers;

[ApiController]
[Route("api/orders")]
[Produces("application/json")]
public class OrdersController : ControllerBase
{
    private readonly OrderStore _store;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateOrderDto> _createValidator;
    private readonly IValidator<UpdateOrderQuantityDto> _quantityValidator;

    public OrdersController(
        OrderStore store,
        IMapper mapper,
        IValidator<CreateOrderDto> createValidator,
        IValidator<UpdateOrderQuantityDto> quantityValidator)
    {
        _store = store;
        _mapper = mapper;
        _createValidator = createValidator;
        _quantityValidator = quantityValidator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<OrderResponseDto>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<OrderResponseDto>> GetAll()
    {
        return Ok(_mapper.Map<List<OrderResponseDto>>(_store.GetAll()));
    }

    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(OrderResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<OrderResponseDto> Create([FromBody] CreateOrderDto request)
    {
        var validation = _createValidator.Validate(request);
        if (!validation.IsValid)
        {
            return ValidationProblem(validation.ToProblemDetails());
        }

        var order = _store.Add(_mapper.Map<Order>(request));
        return StatusCode(StatusCodes.Status201Created,
            _mapper.Map<OrderResponseDto>(order));
    }

    [HttpPut("{id:int}/quantity")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(OrderResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public ActionResult<OrderResponseDto> UpdateQuantity(
        [FromRoute] int id, [FromBody] UpdateOrderQuantityDto request)
    {
        var validation = _quantityValidator.Validate(request);
        if (!validation.IsValid)
        {
            return ValidationProblem(validation.ToProblemDetails());
        }

        var order = _store.GetById(id);
        if (order == null)
        {
            return NotFound(new ErrorResponse
            {
                Error = $"Замовлення з id={id} не знайдено"
            });
        }

        _mapper.Map(request, order);
        return Ok(_mapper.Map<OrderResponseDto>(order));
    }

    [HttpPut("{id:int}/status")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(OrderResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public ActionResult<OrderResponseDto> UpdateStatus(
        [FromRoute] int id, [FromBody] UpdateOrderStatusDto request)
    {
        var order = _store.GetById(id);
        if (order == null)
        {
            return NotFound(new ErrorResponse
            {
                Error = $"Замовлення з id={id} не знайдено"
            });
        }

        _mapper.Map(request, order);
        return Ok(_mapper.Map<OrderResponseDto>(order));
    }
}
