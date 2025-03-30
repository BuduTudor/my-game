using System.Text.Json.Serialization;

namespace MyGame.Infrastructure.Responses;

public class ConflictExceptionResponseMessage : ExceptionResponseMessage
{
    [JsonPropertyName("entityId")]
    public required object EntityId { get; set; }

    [JsonPropertyName("entityName")]
    public required string EntityName { get; set; }
}
