namespace MessagesApi.Models;

public class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string? ImagePath { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
