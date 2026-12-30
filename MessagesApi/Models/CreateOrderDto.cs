namespace MessagesApi.Models;

public class CreateOrderDto
{
    public DateOnly? OrderDate { get; set; }

    public int ItemsCount { get; set; }

    public decimal ItemsCost { get; set; }

    public string? Comment { get; set; }
}
