using System.Text.Json.Serialization;

namespace MyGame.Packages.Contracts.Models;

public class PackageRound
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("themes")]
    public List<PackageTheme> Themes { get; init; } = [];

    [JsonPropertyName("isFinal")]
    public bool IsFinal { get; init; }
}
