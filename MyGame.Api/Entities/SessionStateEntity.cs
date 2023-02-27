using MyGame.Api.Models;
using Newtonsoft.Json;

namespace MyGame.Api.Entities;

public class SessionStateEntity
{
    public Guid SessionId { get; set; }
    public SessionEntity Session { get; set; }
    public string StateJson { get; set; } = string.Empty;
    public GameSession State => JsonConvert.DeserializeObject<GameSession>(StateJson)
        ?? throw new ArgumentException("Invalid State");
}
