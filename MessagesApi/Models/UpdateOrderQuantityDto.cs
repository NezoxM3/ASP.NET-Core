using System.ComponentModel.DataAnnotations;

namespace MessagesApi.Models;

public class UpdateOrderQuantityDto
{
    [Range(1, int.MaxValue,
        ErrorMessage = "Кількість товарів має бути більшою за нуль")]
    public int ItemsCount { get; set; }
}
