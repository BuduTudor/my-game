using Mediator;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Operations;

namespace MyGame.Sessions.Services;

public interface IGameCoordinator
{
    Task ExecuteOperationAsync(Guid sessionId, IGameSessionOperation operation);
    Task DisconnectUserAsync(Guid userId);
    Task SendGameStateAsync(Guid sessionId);
    Task ExecuteCommandAsync(ICommand command);
    Task SendPartialUpdateAsync(Guid sessionId, Func<GameState, object> selector);
    Task SendMessageToSession(Guid sessionId, string methodName, object value);
}
