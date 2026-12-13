using System.ComponentModel.DataAnnotations;

namespace MessagesApi.Models;

public class CreateOrderDto
{
    [Required(ErrorMessage = "Вкажіть дату замовлення")]
    public DateOnly? OrderDate { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Кількість товарів має бути більшою за нуль")]
    public int ItemsCount { get; set; }

    [Range(0.01, 1_000_000_000,
        ErrorMessage = "Вартість товарів має бути більшою за нуль")]
    public decimal ItemsCost { get; set; }

    [StringLength(200,
        ErrorMessage = "Коментар не може бути довшим за 200 символів")]
    public string? Comment { get; set; }
}
