using System.Text.Json.Serialization;

namespace MyGame.Packages.Contracts.Models;

public class PackageTheme
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("comments")]
    public string? Comments { get; init; }

    [JsonPropertyName("questions")]
    public List<PackageQuestion> Questions { get; set; } = [];
}
