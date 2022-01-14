using MyGame.Api.Commands;
using MyGame.Api.Models;

namespace MyGame.Api.Services
{
    public interface IGameCoordinator
    {
        Task<Guid> CreateGameAsync(CreateGameSessionCommand command);
        Task<GameState?> JoinSessionAsync(Guid sessionId, Guid userId);
        Task DisconnectUserAsync(Guid userId);
        Task<bool> ReadinessCheckAsync(Guid sessionId, Guid userId);
        Task<bool> StartGameAsync(Guid sessionId, Guid userId);
        Task SelectQuestion(Guid sessionId, Guid questionId, Guid userId);
        Task SendGameStateAsync(Guid sessionId);
        Task SendPartialUpdateAsync(Guid sessionId, Func<GameState, object> selector);
        Task SendPlayerAvatarsAsync(Guid sessionId);
        Task SelectPlayer(Guid sessionId, Guid playerId, Guid userId);
        Task ExecuteGameLogic();
        Task PauseGame(Guid sessionId);
        Task RestartGameAsync(Guid sessionId, Guid userId);
        Task PlayerWantsToAnswerAsync(Guid sessionId, Guid userId);
        Task AnswerCorrectnessAsync(Guid sessionId, Guid userId, bool value);
        Task SubmitBet(Guid sessionId, GameSessionBetCommand bet);
        Task SelectNextRound(Guid sessionId, Guid userId);
        Task RemoveTheme(Guid sessionId, Guid themeId, Guid userId);
        Task SubmitFinaleAnswer(Guid sessionId, GameSessionFinaleAnswerCommand answer);
    }
}
