using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Operations;

namespace MyGame.Sessions.Services;

public interface IGameCoordinator
{
    Task<bool> CanJoinAsync(Guid sessionId, Guid userId);
    Task ExecuteOperationAsync(Guid sessionId, IGameSessionOperation operation);
    Task DisconnectUserAsync(Guid userId);
    Task SendGameStateAsync(Guid sessionId);
    Task SendPartialUpdateAsync(Guid sessionId, Func<GameState, object> selector);
    Task SendPlayerAvatarsAsync(Guid sessionId);
    Task SendMessageToSession(Guid sessionId, string methodName, object value);
    Task ExecuteGameLogicAsync();
    Task DeleteSessionAsync(Guid sessionId);
}
