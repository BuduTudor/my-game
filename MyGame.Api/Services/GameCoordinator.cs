using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MyGame.Api.Commands;
using MyGame.Api.DataAccess;
using MyGame.Api.Entities;
using MyGame.Api.Extensions;
using MyGame.Api.Hubs;
using MyGame.Api.Models;
using MyGame.Api.Options;
using Newtonsoft.Json;
using System.Collections.Concurrent;

namespace MyGame.Api.Services
{
    public class GameCoordinator : IGameCoordinator
    {
        private readonly MyGameContext _myGameContext;
        private readonly IHubContext<SessionHub> _sessionHub;
        private readonly StorageOptions _storageOptions;
        private static readonly ConcurrentDictionary<Guid, GameSession> _gameSessions = new ConcurrentDictionary<Guid, GameSession>();
        private static readonly Random _random = new Random();
        private static readonly object _mutex = new object();

        public GameCoordinator(MyGameContext myGameContext, IHubContext<SessionHub> sessionHub, IOptions<StorageOptions> storageOptions = null)
        {
            _myGameContext = myGameContext;
            _sessionHub = sessionHub;
            _storageOptions = storageOptions?.Value ?? new StorageOptions();
        }

        public async Task<Guid> CreateGameAsync(CreateGameSessionCommand command)
        {
            var showman = await _myGameContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == command.ShowmanId);
            var package = await _myGameContext.Packages.AsNoTracking().FirstOrDefaultAsync(x => x.Id == command.PackageId);

            if (showman == null || package == null) throw new Exception("Prerequisite details not found");

            var gameSession = new GameSession
            {
                Id = Guid.NewGuid(),
                CreatedOn = DateTime.UtcNow,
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
                Rounds = package.Package.Rounds.Round.Select((x, i) => x.ToGameSessionRound(i, Path.Combine(_storageOptions.Path, package.Id.ToString()))).ToList(),
                CurrentQuestion = null,
                Rules = showman.ToGameSessionRules()
            };
            var session = new SessionEntity
            {
                Id = gameSession.Id,
                Name = gameSession.Name,
                CreatedOn = gameSession.CreatedOn,
                SessionJson = JsonConvert.SerializeObject(gameSession)
            };

            await _myGameContext.Sessions.AddAsync(session);
            await _myGameContext.SaveChangesAsync();

            return session.Id;
        }

        public async Task<GameState?> JoinSessionAsync(Guid sessionId, Guid userId)
        {
            var gameSession = await LoadGameSessionAsync(sessionId);
            if (gameSession == null) return null;

            if (gameSession.Showman.Id == userId)
            {
                var showman = await _myGameContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == userId);
                if (showman == null) return null;

                gameSession.Showman.UpdateFrom(showman);

                await SaveSessionAsync(gameSession);

                return gameSession.ToGameState();
            }

            if (gameSession.Players.Any(x => x.Id == userId))
            {
                var user = await _myGameContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == userId);
                if (user == null) return null;

                var player = gameSession.Players.First(x => x.Id == userId);
                player.UpdateFrom(user);

                await SaveSessionAsync(gameSession);

                return gameSession.ToGameState();
            }

            if (gameSession.Players.Count < gameSession.MaximumNumberOfPlayers)
            {
                var player = await _myGameContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == userId);
                if (player == null) return null;

                gameSession.Players.Add(new GameSessionParticipant
                {
                    Avatar = player.Avatar,
                    CurrentScore = 0,
                    NickName = player.NickName ?? player.Username,
                    Id = userId,
                    IsDisconnected = false
                });
                await SaveSessionAsync(gameSession);

                return gameSession.ToGameState();
            }

            return null;
        }

        public async Task DisconnectUserAsync(Guid userId)
        {
            foreach (var gameSession in _gameSessions.Values.Where(x => x != null && x.FinishedOn == null))
            {
                var player = gameSession.Players.FirstOrDefault(x => x.Id == userId);
                if (player != null)
                {
                    player.IsDisconnected = true;
                }

                if (gameSession.Showman.Id == userId)
                {
                    gameSession.Showman.IsDisconnected = true;
                }

                await SaveSessionAsync(gameSession);
                await SendPartialUpdateAsync(gameSession.Id, (state) => new
                {
                    state.Players,
                    state.Showman
                });
            }
        }

        public async Task SendGameStateAsync(Guid sessionId)
        {
            var gameSession = await LoadGameSessionAsync(sessionId);
            if (gameSession == null) return;

            var state = gameSession.ToGameState();
            await SendMessageToSession(sessionId, "GameState", state);
        }

        public async Task SendPartialUpdateAsync(Guid sessionId, Func<GameState, object> selector)
        {
            var gameSession = await LoadGameSessionAsync(sessionId);
            if (gameSession == null) return;

            var state = gameSession.ToGameState();
            var update = selector(state);

            await SendMessageToSession(sessionId, "PartialUpdate", update);
        }

        public async Task SendPlayerAvatarsAsync(Guid sessionId)
        {
            var gameSession = await LoadGameSessionAsync(sessionId);
            if (gameSession == null) return;

            var avatars = gameSession.Players.Union(new[] { gameSession.Showman }).Select(x => x.ToParticipantAvatar()).ToList();
            await SendMessageToSession(sessionId, "Avatars", avatars);
        }

        public async Task<bool> ReadinessCheckAsync(Guid sessionId, Guid userId)
        {
            var gameSession = await LoadGameSessionAsync(sessionId);
            if (gameSession == null) return false;

            if (gameSession.IsStarted) return true;

            var player = gameSession.Players.FirstOrDefault(x => x.Id == userId);
            if (player == null) return false;

            player.IsReady = !player.IsReady;

            await SaveSessionAsync(gameSession);
            await SendPartialUpdateAsync(sessionId, (state) => new
            {
                state.Players
            });

            if (gameSession.Players.All(x => x.IsReady))
            {
                await StartGameAsync(sessionId, userId);
            }

            return true;
        }

        public async Task<bool> StartGameAsync(Guid sessionId, Guid userId)
        {
            var gameSession = await LoadGameSessionAsync(sessionId);
            if (gameSession == null) return false;

            if (gameSession.Showman.Id != userId && gameSession.Players.All(x => x.Id != userId)) return false;

            if (gameSession.Showman.Id != userId && gameSession.Players.Count < gameSession.MaximumNumberOfPlayers) return false;

            gameSession.IsStarted = true;
            gameSession.PresentingRound = true;
            gameSession.Timer = new GameSessionTimer(3);

            await SaveSessionAsync(gameSession);
            await SendPartialUpdateAsync(sessionId, (state) => new
            {
                state.IsStarted,
                state.PresentingRound,
                state.Timer
            });

            return true;
        }

        public async Task SelectQuestion(Guid sessionId, Guid questionId, Guid userId)
        {
            var gameSession = await LoadGameSessionAsync(sessionId);
            if (gameSession == null) return;

            if (!gameSession.IsStarted || gameSession.PausedAt != null || gameSession.CurrentQuestion != null) return;

            if (gameSession.UserSelectingQuestion != userId) return;

            var (theme, question) = FindQuestion(gameSession.Rounds[gameSession.CurrentRound - 1], questionId);
            if (question == null || theme == null) return;

            gameSession.CurrentQuestion = new GameSessionCurrentQuestion
            {
                Id = questionId,
                QuestionContent = question.QuestionContent,
                QuestionMediaType = question.QuestionMediaType,
                AnswerContent = question.AnswerContent,
                AnswerMediaType = question.AnswerMediaType,
                SelectedBy = userId,
                Price = question.Price,
                Answer = question.Answer,
                ThemeName = theme.Name,
                IsSecretQuesiton = question.IsSecretQuestion
            };
            gameSession.UserSelectingQuestion = null;
            gameSession.LastQuestionSelectedBy = userId;

            if (question.IsSecretQuestion && gameSession.Players.Where(x => x.Id != userId && !x.IsDisconnected).Count() >= 1)
            {
                gameSession.Timer = new GameSessionTimer(gameSession.Rules.TimeToGiveSecretQuestionAway);
                gameSession.UserSelectingPlayer = userId;
            }
            else if (question.IsAuction)
            {
                gameSession.Timer = new GameSessionTimer(gameSession.Rules.TimeToMakeABet);
            }
            else
            {
                gameSession.Timer = new GameSessionTimer(gameSession.Rules.TimeToAnswerQuestion);
            }

            await SaveSessionAsync(gameSession);
            await SendPartialUpdateAsync(sessionId, (state) => new
            {
                state.Timer,
                state.CurrentQuestion,
                state.UserSelectingQuestion,
                state.UserSelectingPlayer
            });
        }

        public async Task SelectPlayer(Guid sessionId, Guid playerId, Guid userId)
        {
            var gameSession = await LoadGameSessionAsync(sessionId);
            if (gameSession?.UserSelectingPlayer == null) return;

            if (gameSession.Showman.Id == playerId) return;

            if (gameSession.UserSelectingPlayer != userId) return;

            gameSession.UserSelectingPlayer = null;
            if (gameSession.CurrentQuestion?.IsSecretQuesiton ?? false)
            {
                gameSession.Timer = new GameSessionTimer(gameSession.Rules.TimeToAnswerQuestion);
                gameSession.UserAnsweringQuestion = playerId;
                gameSession.LastQuestionSelectedBy = playerId;
            }
            else
            {
                gameSession.UserSelectingQuestion = playerId;
                gameSession.Timer = new GameSessionTimer(gameSession.Rules.TimeToChooseQuestionByPlayers);
            }

            await SaveSessionAsync(gameSession);
            await SendPartialUpdateAsync(sessionId, (state) => new
            {
                state.UserSelectingPlayer,
                state.UserSelectingQuestion,
                state.UserAnsweringQuestion,
                state.Timer
            });
        }

        public async Task ExecuteGameLogic()
        {
            foreach (var session in _gameSessions.Values.Where(x => x != null && x.IsStarted && x.FinishedOn == null && x.PausedAt == null))
            {
                if (session.Timer == null || (DateTime.UtcNow - session.Timer.StartedAt).TotalMilliseconds < session.Timer.TotalTime) continue;

                session.Timer = null;

                if (session.PresentingRound)
                {
                    session.PresentingRound = false;
                    session.UserSelectingPlayer = session.Showman.Id;
                    session.Timer = new GameSessionTimer(session.Rules.TimeToGiveSecretQuestionAway);
                    await SaveSessionAsync(session);
                    await SendPartialUpdateAsync(session.Id, (state) => new
                    {
                        state.PresentingRound,
                        state.UserSelectingPlayer,
                        state.Timer
                    });
                    continue;
                }

                if (session.UserSelectingPlayer != null)
                {
                    await SelectRandomEligiblePlayer(session);
                    continue;
                }

                if (session.UserSelectingQuestion != null && !session.DisplayingCorrectAnswer)
                {
                    var questions = session.Rounds[session.CurrentRound - 1].Themes.SelectMany(x => x.Questions).ToList();
                    var question = questions[_random.Next(questions.Count)];
                    await SelectQuestion(session.Id, question.Id, session.UserSelectingQuestion.Value);
                    continue;
                }

                if (session.UserSelectingQuestion != null && session.DisplayingCorrectAnswer)
                {
                    session.CurrentQuestion = null;
                    session.DisplayingCorrectAnswer = false;
                    session.Timer = new GameSessionTimer(session.Rules.TimeToChooseQuestionByPlayers);
                    await SaveSessionAsync(session);
                    await SendPartialUpdateAsync(session.Id, (state) => new
                    {
                        state.CurrentQuestion,
                        state.DisplayingCorrectAnswer,
                        state.Timer
                    });
                    continue;
                }

                if (session.CurrentQuestion != null)
                {
                    if (session.CurrentQuestion.IsSecretQuesiton && session.UserSelectingPlayer != null)
                    {
                        await SelectRandomEligiblePlayer(session);
                        continue;
                    }

                    if (!session.ShowmanDeciding && session.UserAnsweringQuestion != null)
                    {
                        session.ShowmanDeciding = true;
                        session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion);
                        await SaveSessionAsync(session);
                        await SendPartialUpdateAsync(session.Id, (state) => new
                        {
                            state.ShowmanDeciding,
                            state.Timer
                        });
                        continue;
                    }

                    await AnswerCorrectnessAsync(session.Id, session.Showman.Id, false);
                }
            }
        }

        public async Task PauseGame(Guid sessionId)
        {
            var gameSession = await LoadGameSessionAsync(sessionId);
            if (gameSession == null) return;

            if (gameSession.PausedAt == null)
            {
                gameSession.PausedAt = DateTime.UtcNow;
                gameSession.Timer?.Pause();
            }
            else
            {
                gameSession.PausedAt = null;
                gameSession.Timer?.Unpause();
            }

            await SaveSessionAsync(gameSession);
            await SendPartialUpdateAsync(sessionId, (state) => new
            {
                state.IsPaused,
                state.Timer
            });
        }

        public async Task RestartGameAsync(Guid sessionId, Guid userId)
        {
            var gameSession = await LoadGameSessionAsync(sessionId);
            if (gameSession == null || gameSession.Showman.Id != userId) return;

            gameSession.IsStarted = false;
            gameSession.PausedAt = null;
            gameSession.FinishedOn = null;
            gameSession.UserSelectingPlayer = null;
            gameSession.UserSelectingQuestion = null;
            gameSession.PresentingRound = false;
            gameSession.CurrentQuestion = null;
            gameSession.Timer = null;
            gameSession.PreviousTimer = null;
            gameSession.UserAnsweringQuestion = null;
            gameSession.ShowmanDeciding = false;
            gameSession.CurrentRound = 1;
            gameSession.Rounds.ForEach(x =>
            {
                x.Themes.ForEach(y =>
                {
                    y.Questions.ForEach(z =>
                    {
                        z.IsComplete = false;
                    });
                });
            });
            gameSession.Players.ForEach(x =>
            {
                x.CurrentScore = 0;
                x.IsReady = false;
            });

            await SaveSessionAsync(gameSession);
            await SendGameStateAsync(sessionId);
        }

        public async Task PlayerWantsToAnswerAsync(Guid sessionId, Guid userId)
        {
            var gameSession = await LoadGameSessionAsync(sessionId);
            if (gameSession == null || gameSession.Showman.Id == userId) return;

            if (gameSession.CurrentQuestion == null ||
                gameSession.Showman.Id == userId ||
                gameSession.PausedAt != null ||
                gameSession.UserAnsweringQuestion != null ||
                gameSession.WrongAnswers.Any(x => x == userId)) return;

            lock (_mutex)
            {
                if (gameSession.UserAnsweringQuestion == null)
                {
                    gameSession.UserAnsweringQuestion = userId;
                }
            }

            if (gameSession.UserAnsweringQuestion == userId)
            {
                gameSession.Timer?.Pause();
                gameSession.PreviousTimer = gameSession.Timer;
                gameSession.Timer = new GameSessionTimer(gameSession.Rules.TimeToAnswerQuestion);

                await SaveSessionAsync(gameSession);
                await SendPartialUpdateAsync(sessionId, (state) => new
                {
                    state.UserAnsweringQuestion,
                    state.Timer
                });
            }
        }

        public async Task AnswerCorrectnessAsync(Guid sessionId, Guid userId, bool value)
        {
            var gameSession = await LoadGameSessionAsync(sessionId);
            if (gameSession == null || gameSession.Showman.Id != userId) return;

            if (gameSession.CurrentQuestion == null) return;

            if (gameSession.UserAnsweringQuestion == null)
            {
                MarkCurrentQuestionAsComplete(gameSession);

                gameSession.UserSelectingQuestion = gameSession.LastQuestionSelectedBy;
                gameSession.Timer = new GameSessionTimer(3);
                gameSession.DisplayingCorrectAnswer = true;

                await SaveSessionAsync(gameSession);
                await SendPartialUpdateAsync(sessionId, (state) => new
                {
                    state.UserSelectingQuestion,
                    state.Timer,
                    state.Round,
                    state.DisplayingCorrectAnswer
                });
                return;
            }

            if (!value) gameSession.WrongAnswers.Add(gameSession.UserAnsweringQuestion.Value);

            var player = gameSession.Players.First(x => x.Id == gameSession.UserAnsweringQuestion.Value);
            player.CurrentScore += value ? gameSession.CurrentQuestion.Price : (gameSession.Rules.NoPenaltyForWrongAnswer ? 0 : -gameSession.CurrentQuestion.Price);

            gameSession.ShowmanDeciding = false;
            gameSession.Timer = gameSession.PreviousTimer;
            gameSession.Timer?.Unpause();
            gameSession.PreviousTimer = null;

            if (value || gameSession.CurrentQuestion.IsSecretQuesiton || gameSession.WrongAnswers.Count == gameSession.Players.Count)
            {
                MarkCurrentQuestionAsComplete(gameSession);
                gameSession.UserSelectingQuestion = value ? gameSession.UserAnsweringQuestion : gameSession.LastQuestionSelectedBy;
                gameSession.WrongAnswers.Clear();
                gameSession.Timer = new GameSessionTimer(3);
                gameSession.DisplayingCorrectAnswer = true;
            }

            gameSession.UserAnsweringQuestion = null;
            await SaveSessionAsync(gameSession);
            await SendPartialUpdateAsync(sessionId, (state) => new
            {
                state.Players,
                state.ShowmanDeciding,
                state.Timer,
                state.UserSelectingQuestion,
                state.UserAnsweringQuestion,
                state.Round,
                state.DisplayingCorrectAnswer
            });
        }

        private async Task<GameSession?> LoadGameSessionAsync(Guid sessionId)
        {
            if (!_gameSessions.ContainsKey(sessionId))
            {
                var session = await _myGameContext.Sessions.FindAsync(sessionId);
                if (session == null) return null;

                _gameSessions.TryAdd(sessionId, session.Session);
            }

            return _gameSessions[sessionId];
        }

        private async Task SaveSessionAsync(GameSession session)
        {
            var entity = await _myGameContext.Sessions.FindAsync(session.Id);
            if (entity == null) return;

            entity.SessionJson = JsonConvert.SerializeObject(session);
            await _myGameContext.SaveChangesAsync();
        }

        private async Task SendMessageToSession(Guid sessionId, string methodName, object value)
        {
            await _sessionHub.Clients.Groups(sessionId.ToString()).SendAsync(methodName, value);
        }

        private async Task SelectRandomEligiblePlayer(GameSession session)
        {
            var minScore = session.Players.Min(x => x.CurrentScore);
            var eligiblePlayers = session.Players.Where(x => x.CurrentScore == minScore).ToList();
            var player = eligiblePlayers[_random.Next(eligiblePlayers.Count)];
            await SelectPlayer(session.Id, player.Id, session.Showman.Id);
        }

        private static (GameSessionTheme?, GameSessionQuestion?) FindQuestion(GameSessionRound round, Guid questionId)
        {
            foreach (var theme in round.Themes)
            {
                foreach (var question in theme.Questions)
                {
                    if (question.Id == questionId)
                    {
                        return (theme, question);
                    }
                }
            }

            return (null, null);
        }

        private static void MarkCurrentQuestionAsComplete(GameSession session)
        {
            if (session.CurrentQuestion == null) return;

            var (_, question) = FindQuestion(session.Rounds[session.CurrentRound - 1], session.CurrentQuestion.Id);
            if (question != null)
            {
                question.IsComplete = true;
            }
        }
    }
}
