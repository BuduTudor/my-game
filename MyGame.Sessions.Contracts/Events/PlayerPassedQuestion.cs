using System.Text.Json.Serialization;

namespace MyGame.Sessions.Contracts.Events;

public class PlayerPassedQuestion : Event
{
    [JsonPropertyName("questionId")]
    public Guid QuestionId { get; set; }

    [JsonPropertyName("playerId")]
    public Guid PlayerId { get; set; }
}