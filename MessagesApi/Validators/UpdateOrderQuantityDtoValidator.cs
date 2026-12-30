using FluentValidation;
using MessagesApi.Models;

namespace MessagesApi.Validators;

public class UpdateOrderQuantityDtoValidator : AbstractValidator<UpdateOrderQuantityDto>
{
    public UpdateOrderQuantityDtoValidator()
    {
        RuleFor(x => x.ItemsCount)
            .GreaterThan(0).WithMessage("Кількість товарів має бути більшою за нуль");
    }
}
