using System.Text.Json.Serialization;

namespace MyGame.Sessions.Contracts.Events;

public class PlayerSelected : Event
{
    [JsonPropertyName("playerId")]
    public Guid PlayerId { get; set; }
    [JsonPropertyName("selectedBy")]
    public Guid? SelectedBy { get; set; }
}