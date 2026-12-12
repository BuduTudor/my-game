using System.Text.Json.Serialization;

namespace MyGame.Sessions.Contracts.Events;

public class QuestionAnswered : Event
{
    [JsonPropertyName("questionId")]
    public Guid QuestionId { get; set; }

    [JsonPropertyName("playerId")]
    public Guid? PlayerId { get; set; }

    [JsonPropertyName("correct")]
    public bool Correct { get; set; }
    
    [JsonPropertyName("change")]
    public int Change { get; set; }
}
