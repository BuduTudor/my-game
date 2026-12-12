using System.Text.Json.Serialization;

namespace MyGame.Sessions.Contracts.Events;

public class PlayerReady : Event
{
    [JsonPropertyName("playerId")]
    public Guid PlayerId { get; set; }
}