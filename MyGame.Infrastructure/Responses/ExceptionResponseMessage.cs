using System.Text.Json.Serialization;

namespace MyGame.Infrastructure.Responses;

[JsonDerivedType(typeof(ConflictExceptionResponseMessage))]
[JsonDerivedType(typeof(NotFoundExceptionResponseMessage))]
public class ExceptionResponseMessage
{
    [JsonPropertyName("reference")]
    public Guid Reference { get; set; } = Guid.NewGuid();

    [JsonPropertyName("message")]
    public string? Message { get; set; }
}
