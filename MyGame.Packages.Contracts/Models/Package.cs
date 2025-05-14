using System.Text.Json.Serialization;

namespace MyGame.Packages.Contracts.Models;

public class Package
{
    [JsonPropertyName("id")]
    public Guid Id { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("rounds")]
    public List<PackageRound> Rounds { get; init; } = [];
}
