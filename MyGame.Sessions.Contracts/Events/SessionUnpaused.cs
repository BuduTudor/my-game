using System.Text.Json.Serialization;

namespace MyGame.Sessions.Contracts.Events;

public class SessionUnpaused : Event
{
    [JsonPropertyName("unpausedBy")]
    public Guid UnpausedBy { get; set; }
}