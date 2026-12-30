using FluentValidation;
using MessagesApi.Models;

namespace MessagesApi.Validators;

public class AuthRequestValidator : AbstractValidator<AuthRequest>
{
    public AuthRequestValidator()
    {
        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Вкажіть пошту")
            .EmailAddress().WithMessage("Некоректна адреса пошти");

        RuleFor(x => x.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Вкажіть пароль")
            .Length(6, 100).WithMessage("Пароль має містити від 6 до 100 символів");
    }
}
