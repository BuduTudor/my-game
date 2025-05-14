using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Services;

public interface IGameStateSender
{
    Task SendGameStateAsync(Guid sessionId);
    Task SendPartialUpdateAsync(Guid sessionId, Func<GameState, object> selector);
}
