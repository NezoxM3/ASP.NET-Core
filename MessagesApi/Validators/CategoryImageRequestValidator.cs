using FluentValidation;
using MessagesApi.Models;

namespace MessagesApi.Validators;

public class CategoryImageRequestValidator : AbstractValidator<CategoryImageRequest>
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

    private const long MaxSize = 5 * 1024 * 1024;

    public CategoryImageRequestValidator()
    {
        RuleFor(x => x.File)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("Оберіть файл зображення")
            .Must(f => f!.Length > 0).WithMessage("Файл порожній")
            .Must(f => f!.Length <= MaxSize).WithMessage("Файл завеликий: максимум 5 МБ")
            .Must(f => AllowedExtensions.Contains(Path.GetExtension(f!.FileName).ToLowerInvariant()))
            .WithMessage("Дозволені формати: JPG, PNG, GIF, WEBP");
    }
}
