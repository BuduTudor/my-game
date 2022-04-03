using MyGame.Api.Commands;
using MyGame.Api.Models;
using MyGame.Api.Operations;

namespace MyGame.Api.Services
{
    public interface IGameCoordinator
    {
        Task<Guid> CreateGameAsync(CreateGameSessionCommand command);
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
}
