using System.Text.Json.Serialization;

namespace MyGame.Packages.Contracts.Models;

public class PackageRound
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("themes")]
    public List<PackageTheme> Themes { get; set; } = [];

    [JsonPropertyName("isFinal")]
    public bool IsFinal { get; set; }
}
