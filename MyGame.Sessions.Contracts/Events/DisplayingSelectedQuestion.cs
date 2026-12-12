using System.Text.Json.Serialization;

namespace MyGame.Sessions.Contracts.Events;

public class DisplayingSelectedQuestion : Event
{
    [JsonPropertyName("questionId")]
    public Guid QuestionId { get; set; }
}