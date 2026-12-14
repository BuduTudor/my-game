using System.Text.Json.Serialization;

namespace MyGame.Sessions.Contracts.Events;

public class QuestionPriceChosen : Event
{
    [JsonPropertyName("questionId")]
    public Guid QuestionId { get; set; }

    [JsonPropertyName("price")]
    public int Price { get; set; }
}
