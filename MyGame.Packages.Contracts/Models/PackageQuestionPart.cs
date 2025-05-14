using System.Text.Json.Serialization;

namespace MyGame.Packages.Contracts.Models;

public class PackageQuestionPart
{
    [JsonPropertyName("content")]
    public string? Content { get; init; } = string.Empty;

    [JsonPropertyName("mediaType")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public QuestionMediaType MediaType { get; init; }

    [JsonPropertyName("duration")]
    public int? Duration { get; init; }
}
