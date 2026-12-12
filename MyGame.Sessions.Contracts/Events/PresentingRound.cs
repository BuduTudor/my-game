using System.Text.Json.Serialization;

namespace MyGame.Sessions.Contracts.Events;

public class PresentingRound : Event
{
    [JsonPropertyName("round")]
    public int Round { get; set; }
}