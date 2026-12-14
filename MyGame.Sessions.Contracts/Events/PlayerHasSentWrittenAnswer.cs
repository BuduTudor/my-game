using System.Text.Json.Serialization;

namespace MyGame.Sessions.Contracts.Events;

public class PlayerHasSentWrittenAnswer : Event
{
    [JsonPropertyName("questionId")]
    public Guid QuestionId { get; set; }
    
    [JsonPropertyName("playerId")]
    public Guid PlayerId { get; set; }
    
    [JsonPropertyName("answer")]
    public string? Answer { get; set; }
}