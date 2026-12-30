using FluentValidation;
using MessagesApi.Models;

namespace MessagesApi.Validators;

public class CreateOrderDtoValidator : AbstractValidator<CreateOrderDto>
{
    public CreateOrderDtoValidator()
    {
        RuleFor(x => x.OrderDate)
            .NotNull().WithMessage("Вкажіть дату замовлення");

        RuleFor(x => x.ItemsCount)
            .GreaterThan(0).WithMessage("Кількість товарів має бути більшою за нуль");

        RuleFor(x => x.ItemsCost)
            .GreaterThan(0m).WithMessage("Вартість товарів має бути більшою за нуль");

        RuleFor(x => x.Comment)
            .MaximumLength(200).WithMessage("Коментар не може бути довшим за 200 символів");
    }
}
