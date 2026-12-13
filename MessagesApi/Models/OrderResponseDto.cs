namespace MessagesApi.Models;

public class OrderResponseDto
{
    public int Id { get; set; }

    public DateOnly OrderDate { get; set; }

    public int ItemsCount { get; set; }

    public decimal ItemsCost { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsCompleted { get; set; }

    public string Status { get; set; } = "";

    public string? Comment { get; set; }
}
