using System.Text.Json.Serialization;

namespace MyGame.Sessions.Contracts.Events;

public class PlayerWantsToAnswerQuestion : Event
{
    [JsonPropertyName("playerId")]
    public Guid PlayerId { get; set; }
    [JsonPropertyName("questionId")]
    public Guid QuestionId { get; set; }
}