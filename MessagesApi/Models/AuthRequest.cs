using System.ComponentModel.DataAnnotations;

namespace MessagesApi.Models;

public class AuthRequest
{
    [Required(ErrorMessage = "Вкажіть пошту")]
    [EmailAddress(ErrorMessage = "Некоректна адреса пошти")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Вкажіть пароль")]
    [StringLength(100, MinimumLength = 6,
        ErrorMessage = "Пароль має містити від 6 до 100 символів")]
    public string Password { get; set; } = "";
}
