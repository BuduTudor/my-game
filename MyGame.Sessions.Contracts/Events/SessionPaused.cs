using System.Text.Json.Serialization;

namespace MyGame.Sessions.Contracts.Events;

public class SessionPaused : Event
{
    [JsonPropertyName("pausedBy")]
    public Guid PausedBy { get; set; }
}