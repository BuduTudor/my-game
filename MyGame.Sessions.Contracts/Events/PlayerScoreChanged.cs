using System.Text.Json.Serialization;

namespace MyGame.Sessions.Contracts.Events;

public class PlayerScoreChanged : Event
{
    [JsonPropertyName("playerId")]
    public Guid PlayerId { get; set; }
    
    [JsonPropertyName("score")]
    public int Score { get; set; }
}