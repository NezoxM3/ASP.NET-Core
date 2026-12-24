using System.ComponentModel.DataAnnotations;

namespace MessagesApi.Models;

public class CategoryRequest
{
    [Required(ErrorMessage = "Вкажіть назву категорії")]
    [StringLength(100, MinimumLength = 1,
        ErrorMessage = "Назва має містити від 1 до 100 символів")]
    public string Name { get; set; } = "";
}
