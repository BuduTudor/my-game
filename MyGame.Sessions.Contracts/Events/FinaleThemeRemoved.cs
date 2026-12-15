using System.Text.Json.Serialization;

namespace MyGame.Sessions.Contracts.Events;

public class FinaleThemeRemoved : Event
{
    [JsonPropertyName("themeId")]
    public Guid ThemeId { get; set; }
}