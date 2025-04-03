using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MyGame.Database;
using MyGame.Sessions.Actions;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Extensions;
using MyGame.Sessions.Hubs;
using MyGame.Sessions.Operations;
using System.Collections.Concurrent;
using System.Text.Json;

namespace MyGame.Sessions.Services;

public class GameCoordinator : IGameCoordinator
{
    private readonly MyGameContext _myGameContext;
    private readonly IHubContext<SessionHub> _sessionHub;
    private readonly ILogger<GameCoordinator> _logger;
    private static readonly ConcurrentDictionary<Guid, GameSession> _gameSessions = new();
    private readonly List<IGameAction> _actions = new()
    {
        new PresentingRoundAction(),
        new DisplaySponsoredQuestionAction(),
        new UserSelectingPlayerAction(),
        new SelectNextQuestionAction(),
        new SendCurrentQuestionAction(),
        new NextQuestionTransitionAction(),
        new RemoveRandomFinaleThemeAction(),
        new StartCollectingFinaleAnswersAction(),
        new StartCheckingFinaleAnswersAction(),
        new SubmitFinaleAnswerCorrectnessAction(),
        new SessionFinishedAction(),
        new SubmitPlayerBetAction(),
        new ShowmanDecidingAction(),
        new SubmitAnswerCorrectnessAction()
    };

    public GameCoordinator(MyGameContext myGameContext, IHubContext<SessionHub> sessionHub, ILogger<GameCoordinator> logger)
    {
        _myGameContext = myGameContext;
        _sessionHub = sessionHub;
        _logger = logger;
    }

    public async Task<bool> CanJoinAsync(Guid sessionId, Guid userId)
    {
        var session = await LoadGameSessionAsync(sessionId);
        if (session == null) return false;

        return session.Showman.Id == userId ||
            session.Players.Any(x => x.Id == userId) ||
            session.Players.Count < session.MaximumNumberOfPlayers;
    }

    public async Task ExecuteOperationAsync(Guid sessionId, IGameSessionOperation operation)
    {
        var session = await LoadGameSessionAsync(sessionId);
        if (session == null) return;

        try
        {
            await operation.Execute(session, _myGameContext, this);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
        }
    }

    public async Task DisconnectUserAsync(Guid userId)
    {
        foreach (var session in _gameSessions.Values.Where(x => x != null && x.FinishedOn == null))
        {
            var player = session.Players.FirstOrDefault(x => x.Id == userId);
            if (player != null)
            {
                player.IsDisconnected = true;
            }

            if (session.Showman.Id == userId)
            {
                session.Showman.IsDisconnected = true;
            }
            session.RequiresSave = true;

            await SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.Players,
                state.Showman
            });
        }
    }

    public async Task SendGameStateAsync(Guid sessionId)
    {
        var session = await LoadGameSessionAsync(sessionId);
        if (session == null) return;

        var state = session.ToGameState();
        await SendMessageToSession(sessionId, "GameState", state);
    }

    public async Task SendPartialUpdateAsync(Guid sessionId, Func<GameState, object> selector)
    {
        var session = await LoadGameSessionAsync(sessionId);
        if (session == null) return;

        var state = session.ToGameState();
        var update = selector(state);

        await SendMessageToSession(sessionId, "PartialUpdate", update);
    }

    public async Task SendPlayerAvatarsAsync(Guid sessionId)
    {
        var session = await LoadGameSessionAsync(sessionId);
        if (session == null) return;

        var avatars = session.Players.Union(new[] { session.Showman }).Select(x => x.ToParticipantAvatar()).ToList();
        await SendMessageToSession(sessionId, "Avatars", avatars);
    }

    public async Task SendMessageToSession(Guid sessionId, string methodName, object value)
    {
        await _sessionHub.Clients.Groups(sessionId.ToString()).SendAsync(methodName, value);
    }

    public async Task ExecuteGameLogicAsync()
    {
        var availableSessions = _gameSessions.Values.Where(x => x != null).ToList();

        foreach (var session in availableSessions)
        {
            if (session.RequiresSave)
            {
                session.RequiresSave = false;
                session.LastSavedOn = DateTime.UtcNow;
                await SaveSessionAsync(session);
            }

            if (session.FinishedOn != null || (DateTime.UtcNow - session.LastSavedOn).TotalMinutes > 60)
            {
                _gameSessions.TryRemove(session.Id, out _);
                continue;
            }

            if (!session.IsStarted || session.PausedAt != null) continue;

            if (session.Timer == null || (DateTime.UtcNow - session.Timer.StartedAt).TotalMilliseconds < session.Timer.TimeRemaining) continue;

            session.Timer = null;

            var action = _actions.FirstOrDefault(x => x.CanBePerformed(session));
            if (action == null) continue;

            await action.ExecuteAsync(session, this);
        }
    }

    public async Task DeleteSessionAsync(Guid sessionId)
    {
        var session = await _myGameContext.Sessions.FindAsync(sessionId);
        if (session == null) return;

        _gameSessions.TryRemove(sessionId, out _);
        _myGameContext.Remove(session);
        await _myGameContext.SaveChangesAsync();
    }

    private async Task<GameSession?> LoadGameSessionAsync(Guid sessionId)
    {
        if (!_gameSessions.ContainsKey(sessionId))
        {
            var session = await _myGameContext
                .Sessions
                .Include(x => x.State)
                .FirstOrDefaultAsync(x => x.Id == sessionId)
                ;

            if (session == null) return null;

            var sessionState = JsonSerializer.Deserialize<GameSession>(session.State.StateJson);

            _gameSessions.TryAdd(sessionId, sessionState!);
        }

        return _gameSessions[sessionId];
    }

    private async Task SaveSessionAsync(GameSession session)
    {
        var entity = await _myGameContext
            .Sessions
            .Include(x => x.State)
            .Include(x => x.Players)
            .FirstOrDefaultAsync(x => x.Id == session.Id)
            ;
        if (entity == null) return;

        entity.FinishedOn = session.FinishedOn;
        entity.State.StateJson = JsonSerializer.Serialize(session);
        foreach (var player in session.Players)
        {
            if (!entity.Players.Any(x => x.Id == player.Id))
            {
                var user = await _myGameContext.Users.FindAsync(player.Id);
                if (user == null) continue;
                entity.Players.Add(user);
            }
        }
        entity.CurrentRound = session.CurrentRound;
        await _myGameContext.SaveChangesAsync();
    }
}
