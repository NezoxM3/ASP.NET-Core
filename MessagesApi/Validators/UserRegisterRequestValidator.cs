using FluentValidation;
using MessagesApi.Models;

namespace MessagesApi.Validators;

public class UserRegisterRequestValidator : AbstractValidator<UserRegisterRequest>
{
    public UserRegisterRequestValidator()
    {
        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Вкажіть пошту")
            .EmailAddress().WithMessage("Некоректна адреса пошти")
            .MaximumLength(256).WithMessage("Пошта не може бути довшою за 256 символів");

        RuleFor(x => x.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Вкажіть пароль")
            .Length(6, 100).WithMessage("Пароль має містити від 6 до 100 символів");
    }
}
