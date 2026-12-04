using System.ComponentModel.DataAnnotations;

namespace MessagesApi.Models;

public class NewMessageRequest
{
    [Required]
    [EmailAddress]
    public string From { get; set; } = "";

    [Required]
    [StringLength(1000, MinimumLength = 1)]
    public string Text { get; set; } = "";
}
