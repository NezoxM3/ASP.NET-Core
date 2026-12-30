using FluentValidation;
using MessagesApi.Models;

namespace MessagesApi.Validators;

public class CategoryRequestValidator : AbstractValidator<CategoryRequest>
{
    public CategoryRequestValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Вкажіть назву категорії")
            .MaximumLength(100).WithMessage("Назва не може бути довшою за 100 символів");
    }
}
