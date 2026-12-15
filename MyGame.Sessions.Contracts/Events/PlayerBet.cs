using System.Text.Json.Serialization;

namespace MyGame.Sessions.Contracts.Events;

public class PlayerBet : Event
{
    [JsonPropertyName("questionId")]
    public Guid QuestionId { get; set; }

    [JsonPropertyName("playerId")]
    public Guid PlayerId { get; set; }

    [JsonPropertyName("amount")]
    public int Amount { get; set; }

    [JsonPropertyName("isFullSend")]
    public bool IsFullSend { get; set; }
}
