using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MyGame.Api.Actions;
using MyGame.Api.Commands;
using MyGame.Api.Extensions;
using MyGame.Api.Hubs;
using MyGame.Api.Models;
using MyGame.Api.Operations;
using MyGame.Database;
using MyGame.Database.Entities;
using MyGame.Packages.Models;
using Newtonsoft.Json;
using System.Collections.Concurrent;

namespace MyGame.Api.Services;

public class GameCoordinator : IGameCoordinator
{
    private readonly MyGameContext _myGameContext;
    private readonly IHubContext<SessionHub> _sessionHub;
    private readonly IGameRoundCreator _gameRoundCreator;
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

    public GameCoordinator(MyGameContext myGameContext, IHubContext<SessionHub> sessionHub, IGameRoundCreator gameRoundCreator, ILogger<GameCoordinator> logger)
    {
        _myGameContext = myGameContext;
        _sessionHub = sessionHub;
        _gameRoundCreator = gameRoundCreator;
        _logger = logger;
    }

    public async Task<Guid> CreateGameAsync(CreateGameSessionCommand command)
    {
        var showman = await _myGameContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == command.ShowmanId).ConfigureAwait(false);
        var package = await _myGameContext.Packages.AsNoTracking().FirstOrDefaultAsync(x => x.Id == command.PackageId).ConfigureAwait(false);

        if (showman == null || package == null) throw new Exception("Prerequisite details not found");

        var packageContent = JsonConvert.DeserializeObject<Package>(package.PackageJson);
        var session = new GameSession
        {
            Id = Guid.NewGuid(),
            CreatedOn = DateTime.UtcNow,
            LastSavedOn = DateTime.UtcNow,
            MaximumNumberOfPlayers = command.MaximumNumberOfPlayers,
            Name = command.Name,
            Showman = new GameSessionParticipant
            {
                Id = showman.Id,
                Avatar = showman.Avatar,
                CurrentScore = 0,
                NickName = showman.NickName ?? showman.Username,
                IsDisconnected = false,
                IsReady = false
            },
            Rounds = packageContent!.Rounds.Select((x, i) => _gameRoundCreator.Create(x, i, package.Id)).ToList(),
            CurrentQuestion = null,
            Rules = showman.ToGameSessionRules()
        };
        var sessionEntity = new SessionEntity
        {
            Id = session.Id,
            Name = session.Name,
            CreatedOn = session.CreatedOn,
            MaximumNumberOfPlayers = command.MaximumNumberOfPlayers,
            CurrentRound = 1,
            TotalRounds = packageContent!.Rounds.Count,
            ShowmanId = command.ShowmanId,
            PackageId = command.PackageId,
            State = new SessionStateEntity
            {
                SessionId = session.Id,
                StateJson = JsonConvert.SerializeObject(session)
            }
        };

        await _myGameContext.Sessions.AddAsync(sessionEntity).ConfigureAwait(false);
        await _myGameContext.SaveChangesAsync().ConfigureAwait(false);

        return session.Id;
    }

    public async Task<bool> CanJoinAsync(Guid sessionId, Guid userId)
    {
        var session = await LoadGameSessionAsync(sessionId).ConfigureAwait(false);
        if (session == null) return false;

        return session.Showman.Id == userId ||
            session.Players.Any(x => x.Id == userId) ||
            session.Players.Count < session.MaximumNumberOfPlayers;
    }

    public async Task ExecuteOperationAsync(Guid sessionId, IGameSessionOperation operation)
    {
        var session = await LoadGameSessionAsync(sessionId).ConfigureAwait(false);
        if (session == null) return;

        try
        {
            await operation.Execute(session, _myGameContext, this).ConfigureAwait(false);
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
            }).ConfigureAwait(false);
        }
    }

    public async Task SendGameStateAsync(Guid sessionId)
    {
        var session = await LoadGameSessionAsync(sessionId).ConfigureAwait(false);
        if (session == null) return;

        var state = session.ToGameState();
        await SendMessageToSession(sessionId, "GameState", state).ConfigureAwait(false);
    }

    public async Task SendPartialUpdateAsync(Guid sessionId, Func<GameState, object> selector)
    {
        var session = await LoadGameSessionAsync(sessionId).ConfigureAwait(false);
        if (session == null) return;

        var state = session.ToGameState();
        var update = selector(state);

        await SendMessageToSession(sessionId, "PartialUpdate", update).ConfigureAwait(false);
    }

    public async Task SendPlayerAvatarsAsync(Guid sessionId)
    {
        var session = await LoadGameSessionAsync(sessionId).ConfigureAwait(false);
        if (session == null) return;

        var avatars = session.Players.Union(new[] { session.Showman }).Select(x => x.ToParticipantAvatar()).ToList();
        await SendMessageToSession(sessionId, "Avatars", avatars).ConfigureAwait(false);
    }

    public async Task SendMessageToSession(Guid sessionId, string methodName, object value)
    {
        await _sessionHub.Clients.Groups(sessionId.ToString()).SendAsync(methodName, value).ConfigureAwait(false);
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
                await SaveSessionAsync(session).ConfigureAwait(false);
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

            await action.ExecuteAsync(session, this).ConfigureAwait(false);
        }
    }

    public async Task DeleteSessionAsync(Guid sessionId)
    {
        var session = await _myGameContext.Sessions.FindAsync(sessionId).ConfigureAwait(false);
        if (session == null) return;

        _gameSessions.TryRemove(sessionId, out _);
        _myGameContext.Remove(session);
        await _myGameContext.SaveChangesAsync().ConfigureAwait(false);
    }

    private async Task<GameSession?> LoadGameSessionAsync(Guid sessionId)
    {
        if (!_gameSessions.ContainsKey(sessionId))
        {
            var session = await _myGameContext
                .Sessions
                .Include(x => x.State)
                .FirstOrDefaultAsync(x => x.Id == sessionId)
                .ConfigureAwait(false);

            if (session == null) return null;

            var sessionState = JsonConvert.DeserializeObject<GameSession>(session.State.StateJson);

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
            .ConfigureAwait(false);
        if (entity == null) return;

        entity.FinishedOn = session.FinishedOn;
        entity.State.StateJson = JsonConvert.SerializeObject(session);
        foreach (var player in session.Players)
        {
            if (!entity.Players.Any(x => x.Id == player.Id))
            {
                var user = await _myGameContext.Users.FindAsync(player.Id).ConfigureAwait(false);
                if (user == null) continue;
                entity.Players.Add(user);
            }
        }
        entity.CurrentRound = session.CurrentRound;
        await _myGameContext.SaveChangesAsync().ConfigureAwait(false);
    }
}
