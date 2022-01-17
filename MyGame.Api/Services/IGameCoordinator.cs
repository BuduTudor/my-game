using MyGame.Api.Commands;
using MyGame.Api.Models;

namespace MyGame.Api.Services
{
    public interface IGameCoordinator
    {
        Task<Guid> CreateGameAsync(CreateGameSessionCommand command);
        Task<GameState?> JoinSessionAsync(Guid sessionId, Guid userId);
        Task DisconnectUserAsync(Guid userId);
        Task ChangeUserReadinessAsync(Guid sessionId, Guid userId);
        Task StartGameAsync(Guid sessionId, Guid userId);
        Task SelectQuestionAsync(Guid sessionId, Guid questionId, Guid userId);
        Task SendGameStateAsync(Guid sessionId);
        Task SendPartialUpdateAsync(Guid sessionId, Func<GameState, object> selector);
        Task SendPlayerAvatarsAsync(Guid sessionId);
        Task SelectPlayerAsync(Guid sessionId, Guid playerId, Guid userId);
        Task ExecuteGameLogicAsync();
        Task PauseGameAsync(Guid sessionId);
        Task RestartGameAsync(Guid sessionId, Guid userId);
        Task PlayerWantsToAnswerAsync(Guid sessionId, Guid userId);
        Task SubmitAnswerCorrectnessAsync(Guid sessionId, Guid userId, bool value);
        Task SubmitBetAsync(Guid sessionId, GameSessionBetCommand bet);
        Task SelectNextRoundAsync(Guid sessionId, Guid userId);
        Task RemoveThemeAsync(Guid sessionId, Guid themeId, Guid userId);
        Task SubmitFinaleBetAsync(Guid sessionId, GameSessionFinaleBetCommand command);
        Task SubmitFinaleAnswerAsync(Guid sessionId, GameSessionFinaleAnswerCommand answer);
        Task SkipQuestionAsync(Guid sessionId, Guid userId);
        Task ChangePlayerScoreAsync(Guid sessionId, ChangePlayerScoreCommand command);
        Task DeleteSessionAsync(Guid sessionId);
    }
}
