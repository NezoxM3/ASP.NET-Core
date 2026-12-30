using FluentValidation;
using MessagesApi.Models;

namespace MessagesApi.Validators;

public class NewMessageRequestValidator : AbstractValidator<NewMessageRequest>
{
    public NewMessageRequestValidator()
    {
        RuleFor(x => x.From)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Вкажіть пошту відправника")
            .EmailAddress().WithMessage("Некоректна адреса пошти");

        RuleFor(x => x.Text)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Вкажіть текст повідомлення")
            .MaximumLength(1000).WithMessage("Текст не може бути довшим за 1000 символів");
    }
}
