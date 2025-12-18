using System.Text.Json.Serialization;

namespace MyGame.Packages.Contracts.Models;

public class Package
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("rounds")]
    public List<PackageRound> Rounds { get; init; } = [];
}
