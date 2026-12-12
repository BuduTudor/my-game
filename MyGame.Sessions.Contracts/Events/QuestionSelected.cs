using System.Text.Json.Serialization;

namespace MyGame.Sessions.Contracts.Events;

public class QuestionSelected : Event
{
    [JsonPropertyName("questionId")]
    public Guid QuestionId { get; set; }
    [JsonPropertyName("selectedBy")]
    public Guid? SelectedBy { get; set; }
}