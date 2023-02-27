using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MyGame.Api.Actions;
using MyGame.Api.Commands;
using MyGame.Api.DataAccess;
using MyGame.Api.Entities;
using MyGame.Api.Extensions;
using MyGame.Api.Hubs;
using MyGame.Api.Models;
using MyGame.Api.Operations;
using Newtonsoft.Json;
using System.Collections.Concurrent;

namespace MyGame.Api.Services
{
    public class GameCoordinator : IGameCoordinator
    {
        private readonly MyGameContext _myGameContext;
        private readonly IHubContext<SessionHub> _sessionHub;
        private readonly IGameRoundCreator _gameRoundCreator;
        private readonly ILogger<GameCoordinator> _logger;
        private static readonly ConcurrentDictionary<Guid, GameSession> _gameSessions = new ConcurrentDictionary<Guid, GameSession>();
        private readonly List<IGameAction> _actions = new List<IGameAction>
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
            var showman = await _myGameContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == command.ShowmanId);
            var package = await _myGameContext.Packages.AsNoTracking().FirstOrDefaultAsync(x => x.Id == command.PackageId);

            if (showman == null || package == null) throw new Exception("Prerequisite details not found");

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
                Rounds = package.Package.Rounds.Round.Select((x, i) => _gameRoundCreator.Create(x, i, package.Id)).ToList(),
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
                TotalRounds = package.Package.Rounds.Round.Count,
                ShowmanId = command.ShowmanId,
                PackageId = command.PackageId,
                State = new SessionStateEntity
                {
                    SessionId = session.Id,
                    StateJson = JsonConvert.SerializeObject(session)
                }
            };

            await _myGameContext.Sessions.AddAsync(sessionEntity);
            await _myGameContext.SaveChangesAsync();
            await _sessionHub.Clients.All.SendAsync("SessionCreated", session.Id);

            return session.Id;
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
                _logger.LogError(ex.Message, ex);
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
                    .FirstOrDefaultAsync(x => x.Id == sessionId);

                if (session == null) return null;

                _gameSessions.TryAdd(sessionId, session.State.State);
            }

            return _gameSessions[sessionId];
        }

        private async Task SaveSessionAsync(GameSession session)
        {
            var entity = await _myGameContext
                .Sessions
                .Include(x => x.State)
                .Include(x => x.Players)
                .FirstOrDefaultAsync(x => x.Id == session.Id);
            if (entity == null) return;

            entity.FinishedOn = session.FinishedOn;
            entity.State.StateJson = JsonConvert.SerializeObject(session);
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
}
