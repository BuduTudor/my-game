using System.Text.Json.Serialization;

namespace MyGame.Packages.Contracts.Responses;

public class PackageListItem
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("uploadedOn")]
    public DateTimeOffset UploadedOn { get; set; }

    [JsonPropertyName("uploadedBy")]
    public string UploadedBy { get; set; } = string.Empty;

    [JsonPropertyName("rounds")]
    public ICollection<string> Rounds { get; set; } = [];
}
