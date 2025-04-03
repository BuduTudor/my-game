using System.Text.Json.Serialization;

namespace MyGame.Packages.Contracts.Models;

public class PackageTheme
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("comments")]
    public string? Comments { get; set; }

    [JsonPropertyName("questions")]
    public List<PackageQuestion> Questions { get; set; } = [];
}
