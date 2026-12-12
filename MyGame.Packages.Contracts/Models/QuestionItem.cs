using System.Text.Json.Serialization;

namespace MyGame.Packages.Contracts.Models;

public class QuestionItem
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [JsonPropertyName("mediaType")]
    public MediaType MediaType { get; set; }
    
    [JsonPropertyName("value")]
    public string? Value { get; set; }

    [JsonPropertyName("duration")]
    public int? Duration { get; set; }
}