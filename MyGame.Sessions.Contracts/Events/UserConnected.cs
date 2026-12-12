using System.Text.Json.Serialization;

namespace MyGame.Sessions.Contracts.Events;

public class UserConnected : Event
{
    [JsonPropertyName("userId")]
    public required Guid UserId { get; set; }
    [JsonPropertyName("displayName")]
    public required string DisplayName { get; set; }
}