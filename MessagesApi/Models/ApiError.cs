using System.Text.Json.Serialization;

namespace MessagesApi.Models;

public class ApiError
{
    public int StatusCode { get; set; }

    public string Message { get; set; } = "";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, string[]>? Errors { get; set; }

    public string TraceId { get; set; } = "";
}
