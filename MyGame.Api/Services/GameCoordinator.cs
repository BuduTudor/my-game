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
                Rounds = package.Package.Rounds.Round.Select((x, i) => x.ToGameSessionRound(i, _storageOptions.Path, package.Id)).ToList(),
                CurrentQuestion = null,
                Rules = showman.ToGameSessionRules()
            };
            var sessionEntity = new SessionEntity
            {
                Id = session.Id,
                Name = session.Name,
                CreatedOn = session.CreatedOn,
                SessionJson = JsonConvert.SerializeObject(session)
            };

            await _myGameContext.Sessions.AddAsync(sessionEntity);
            await _myGameContext.SaveChangesAsync();

            return session.Id;
        }

        public async Task<GameState?> JoinSessionAsync(Guid sessionId, Guid userId)
        {
            var session = await LoadGameSessionAsync(sessionId);
            if (session == null) return null;

            if (session.Showman.Id == userId)
            {
                var showman = await _myGameContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == userId);
                if (showman == null) return null;

                session.Showman.UpdateFrom(showman);
                session.RequiresSave = true;

                return session.ToGameState();
            }

            if (session.Players.Any(x => x.Id == userId))
            {
                var user = await _myGameContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == userId);
                if (user == null) return null;

                var player = session.Players.First(x => x.Id == userId);
                player.UpdateFrom(user);
                session.RequiresSave = true;

                return session.ToGameState();
            }

            if (session.Players.Count < session.MaximumNumberOfPlayers)
            {
                var player = await _myGameContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == userId);
                if (player == null) return null;

                session.Players.Add(new GameSessionParticipant
                {
                    Avatar = player.Avatar,
                    CurrentScore = 0,
                    NickName = player.NickName ?? player.Username,
                    Id = userId,
                    IsDisconnected = false
                });
                session.RequiresSave = true;

                return session.ToGameState();
            }

            return null;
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

        public async Task ChangeUserReadinessAsync(Guid sessionId, Guid userId)
        {
            var session = await LoadGameSessionAsync(sessionId);
            if (session == null) return;

            if (session.IsStarted) return;

            var player = session.Players.FirstOrDefault(x => x.Id == userId);
            if (player == null) return;

            player.IsReady = !player.IsReady;
            session.RequiresSave = true;

            await SendPartialUpdateAsync(sessionId, (state) => new
            {
                state.Players
            });

            if (session.Players.All(x => x.IsReady))
            {
                await StartGameAsync(sessionId, userId);
            }
        }

        public async Task StartGameAsync(Guid sessionId, Guid userId)
        {
            var session = await LoadGameSessionAsync(sessionId);
            if (session == null) return;

            if (session.Showman.Id != userId && session.Players.All(x => x.Id != userId)) return;

            if (session.Showman.Id != userId && session.Players.Count < session.MaximumNumberOfPlayers) return;

            session.IsStarted = true;
            session.PresentingRound = true;
            session.Timer = new GameSessionTimer(3);
            session.RequiresSave = true;

            await SendPartialUpdateAsync(sessionId, (state) => new
            {
                state.IsStarted,
                state.PresentingRound,
                state.Timer
            });
        }

        public async Task SelectQuestionAsync(Guid sessionId, Guid questionId, Guid userId)
        {
            var session = await LoadGameSessionAsync(sessionId);
            if (session == null) return;

            if (!session.IsStarted || session.PausedAt != null || session.CurrentQuestion != null) return;

            if (session.UserSelectingQuestion != userId) return;

            var (theme, question) = FindQuestion(session.Rounds[session.CurrentRound - 1], questionId);
            if (question == null || theme == null) return;

            session.CurrentQuestion = question.ToCurrentQuestion(theme, userId);
            session.UserSelectingQuestion = null;
            session.LastQuestionSelectedBy = userId;

            if (question.IsSecretQuestion && session.Players.Where(x => x.Id != userId && !x.IsDisconnected).Count() >= 1)
            {
                session.Timer = new GameSessionTimer(session.Rules.TimeToGiveSecretQuestionAway);
                session.UserSelectingPlayer = userId;
            }
            else if (question.IsAuction)
            {
                session.Timer = new GameSessionTimer(session.Rules.TimeToMakeABet);
                session.UserMakingABet = userId;
                session.CurrentQuestion.NextBetPrice = session.CurrentQuestion.Price;
                var player = session.Players.First(x => x.Id == userId);
                player.MustMakeABet = true;
            }
            else
            {
                session.Timer = new GameSessionTimer(GetTimeToAnswerCurrentQuestion(session));
            }

            session.RequiresSave = true;

            await SendPartialUpdateAsync(sessionId, (state) => new
            {
                state.Timer,
                state.CurrentQuestion,
                state.UserSelectingQuestion,
                state.UserSelectingPlayer,
                state.UserMakingABet,
                state.Players,
                state.BetPrice
            });
        }

        public async Task SelectPlayerAsync(Guid sessionId, Guid playerId, Guid userId)
        {
            var session = await LoadGameSessionAsync(sessionId);
            if (session == null || session.UserSelectingPlayer == null || session.PausedAt != null) return;

            if (session.Showman.Id == playerId) return;

            if (session.UserSelectingPlayer != userId) return;

            session.UserSelectingPlayer = null;
            if (session.CurrentQuestion?.IsSecretQuesiton ?? false)
            {
                session.Timer = new GameSessionTimer(GetTimeToAnswerCurrentQuestion(session));
                session.UserAnsweringQuestion = playerId;
                session.LastQuestionSelectedBy = playerId;
            }
            else
            {
                session.UserSelectingQuestion = playerId;
                session.Timer = new GameSessionTimer(session.Rules.TimeToChooseQuestionByPlayers);
            }

            session.RequiresSave = true;

            await SendPartialUpdateAsync(sessionId, (state) => new
            {
                state.UserSelectingPlayer,
                state.UserSelectingQuestion,
                state.UserAnsweringQuestion,
                state.Timer
            });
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

                if ((DateTime.UtcNow - session.LastSavedOn).TotalMinutes > 60)
                {
                    _gameSessions.TryRemove(session.Id, out _);
                    return;
                }

                if (!session.IsStarted || session.PausedAt != null) continue;

                if (session.FinishedOn != null)
                {
                    _gameSessions.TryRemove(session.Id, out var _);
                    continue;
                }

                if (session.Timer == null || (DateTime.UtcNow - session.Timer.StartedAt).TotalMilliseconds < session.Timer.TimeRemaining) continue;

                session.Timer = null;

                if (session.PresentingRound)
                {
                    session.PresentingRound = false;
                    if (session.IsFinalRound)
                    {
                        session.Timer = new GameSessionTimer(session.Rules.TimeToSelectFinalTheme);
                    }
                    else if (session.UserSelectingQuestion == null)
                    {
                        session.UserSelectingPlayer = session.Showman.Id;
                        session.Timer = new GameSessionTimer(session.Rules.TimeToGiveSecretQuestionAway);
                    }
                    else
                    {
                        session.Timer = new GameSessionTimer(session.Rules.TimeToChooseQuestionByPlayers);
                    }
                    
                    await SendPartialUpdateAsync(session.Id, (state) => new
                    {
                        state.PresentingRound,
                        state.UserSelectingPlayer,
                        state.UserSelectingQuestion,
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
                    var questions = session.Rounds[session.CurrentRound - 1].Themes.SelectMany(x => x.Questions).Where(x => !x.IsComplete).ToList();
                    var question = questions[_random.Next(questions.Count)];
                    await SelectQuestionAsync(session.Id, question.Id, session.UserSelectingQuestion.Value);
                    continue;
                }

                if (session.UserSelectingQuestion != null && session.DisplayingCorrectAnswer)
                {
                    var questions = session.Rounds[session.CurrentRound - 1].Themes.SelectMany(x => x.Questions).Where(x => !x.IsComplete).ToList();
                    if (!questions.Any())
                    {
                        await SelectNextRoundAsync(session.Id, session.Showman.Id);
                        continue;
                    }

                    session.CurrentQuestion = null;
                    session.DisplayingCorrectAnswer = false;
                    session.Timer = new GameSessionTimer(session.Rules.TimeToChooseQuestionByPlayers);
                    await SendPartialUpdateAsync(session.Id, (state) => new
                    {
                        state.CurrentQuestion,
                        state.DisplayingCorrectAnswer,
                        state.Timer
                    });
                    continue;
                }

                if (session.IsFinalRound && session.UserRemovingTheme != null)
                {
                    var themes = session.Rounds[session.CurrentRound - 1].Themes.Where(x => !x.IsRemoved).ToList();
                    var theme = themes[_random.Next(themes.Count)];
                    await RemoveThemeAsync(session.Id, theme.Id, session.UserRemovingTheme.Value);
                    continue;
                }

                if (session.IsFinalRound && session.AnsweringFinalRound)
                {
                    var players = session.Players.Where(x => x.CurrentScore > 0 && !x.IsDisconnected && x.FinalRoundBet == null).ToList();
                    foreach (var player in players)
                    {
                        player.FinalRoundBet = player.CurrentScore;
                    }
                    await TransitionToSubmittingFinaleAnswersAsync(session);
                    continue;
                }

                if (session.IsFinalRound && session.AnsweringFinalRound)
                {
                    var players = session.Players.Where(x => x.CurrentScore > 0 && !x.IsDisconnected && string.IsNullOrWhiteSpace(x.FinalRoundAnswer)).ToList();
                    foreach (var player in players)
                    {
                        player.FinalRoundAnswer = "No Answer";
                    }
                    await TransitionToCheckingFinaleAnswers(session);
                    continue;
                }

                if (session.IsFinalRound && session.UserAwaitingFinaleDecision != null)
                {
                    await SubmitAnswerCorrectnessAsync(session.Id, session.Showman.Id, false);
                    continue;
                }

                if (session.IsFinalRound && session.DisplayingCorrectAnswer)
                {
                    session.DisplayingCorrectAnswer = false;
                    session.FinishedOn = DateTime.UtcNow;
                    session.Timer = null;
                    session.RequiresSave = true;
                    session.CurrentQuestion = null;

                    await SendPartialUpdateAsync(session.Id, (state) => new
                    {
                        state.DisplayingCorrectAnswer,
                        state.Timer,
                        state.IsFinished,
                        state.CurrentQuestion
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

                    if (session.UserMakingABet != null)
                    {
                        await SubmitBetAsync(session.Id, new GameSessionBetCommand
                        {
                            UserId = session.UserMakingABet.Value,
                            Amount = session.CurrentQuestion.NextBetPrice
                        });
                        continue;
                    }

                    if (!session.ShowmanDeciding && session.UserAnsweringQuestion != null)
                    {
                        session.ShowmanDeciding = true;
                        session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion);
                        await SendPartialUpdateAsync(session.Id, (state) => new
                        {
                            state.ShowmanDeciding,
                            state.Timer
                        });
                        continue;
                    }

                    await SubmitAnswerCorrectnessAsync(session.Id, session.Showman.Id, false);
                }
            }
        }

        public async Task PauseGameAsync(Guid sessionId)
        {
            var session = await LoadGameSessionAsync(sessionId);
            if (session == null) return;

            if (session.PausedAt == null)
            {
                session.PausedAt = DateTime.UtcNow;
                session.Timer?.Pause();
            }
            else
            {
                session.PausedAt = null;
                session.Timer?.Unpause();
            }

            session.RequiresSave = true;

            await SendPartialUpdateAsync(sessionId, (state) => new
            {
                state.IsPaused,
                state.Timer
            });
        }

        public async Task RestartGameAsync(Guid sessionId, Guid userId)
        {
            var session = await LoadGameSessionAsync(sessionId);
            if (session == null || session.Showman.Id != userId) return;

            session.IsStarted = false;
            session.PausedAt = null;
            session.FinishedOn = null;
            session.UserSelectingPlayer = null;
            session.UserSelectingQuestion = null;
            session.PresentingRound = false;
            session.CurrentQuestion = null;
            session.Timer = null;
            session.PreviousTimer = null;
            session.UserAnsweringQuestion = null;
            session.ShowmanDeciding = false;
            session.UserMakingABet = null;
            session.CurrentRound = 1;
            session.DisplayingCorrectAnswer = false;
            session.AnsweringFinalRound = false;
            session.UserRemovingTheme = null;
            session.UserAwaitingFinaleDecision = null;
            session.RequiresSave = true;
            session.Rounds.ForEach(x =>
            {
                x.Themes.ForEach(y =>
                {
                    y.IsRemoved = false;
                    y.Questions.ForEach(z =>
                    {
                        z.IsComplete = false;
                    });
                });
            });
            session.Players.ForEach(x =>
            {
                x.CurrentScore = 0;
                x.IsReady = false;
                x.IsFullSend = false;
                x.BetPrice =  null;
                x.PassOnBet = false;
                x.FinalRoundBet = null;
                x.FinalRoundAnswer = null;
                x.DecisionTakenInFinale = false;
            });

            await SendGameStateAsync(sessionId);
        }

        public async Task PlayerWantsToAnswerAsync(Guid sessionId, Guid userId)
        {
            var session = await LoadGameSessionAsync(sessionId);
            if (session == null || session.Showman.Id == userId || session.PausedAt != null) return;

            if (session.CurrentQuestion == null ||
                session.Showman.Id == userId ||
                session.PausedAt != null ||
                session.UserAnsweringQuestion != null ||
                session.UserMakingABet != null ||
                session.WrongAnswers.Any(x => x == userId)) return;

            lock (_mutex)
            {
                if (session.UserAnsweringQuestion == null)
                {
                    session.UserAnsweringQuestion = userId;
                    session.RequiresSave = true;
                }
            }

            if (session.UserAnsweringQuestion == userId)
            {
                session.Timer?.Pause();
                session.PreviousTimer = session.Timer;
                session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion);
                session.RequiresSave = true;

                await SendPartialUpdateAsync(sessionId, (state) => new
                {
                    state.UserAnsweringQuestion,
                    state.Timer
                });
            }
        }

        public async Task SubmitAnswerCorrectnessAsync(Guid sessionId, Guid userId, bool value)
        {
            var session = await LoadGameSessionAsync(sessionId);
            if (session == null || session.Showman.Id != userId || session.PausedAt != null) return;

            if (session.CurrentQuestion == null) return;

            if (session.IsFinalRound && session.UserAwaitingFinaleDecision != null)
            {
                var playerWaitingDecision = session.Players.First(x => x.Id == session.UserAwaitingFinaleDecision.Value);
                playerWaitingDecision.CurrentScore += value ? playerWaitingDecision.FinalRoundBet.Value : -playerWaitingDecision.FinalRoundBet.Value;
                playerWaitingDecision.DecisionTakenInFinale = true;
                session.UserAwaitingFinaleDecision = GetNextFinaleUser(session);
                session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion);

                if (session.UserAwaitingFinaleDecision == null)
                {
                    session.DisplayingCorrectAnswer = true;
                    session.Timer = new GameSessionTimer(Math.Max(10, GetTimeToDisplayCurrentQuestionAnswer(session)));
                }

                session.RequiresSave = true;
                await SendPartialUpdateAsync(sessionId, (state) => new
                {
                    state.Timer,
                    state.DisplayingCorrectAnswer,
                    state.UserAwaitingFinaleDecision,
                    state.Players
                });
                return;
            }

            session.Players.ForEach(x =>
            {
                x.BetPrice = null;
                x.IsFullSend = false;
                x.MustMakeABet = false;
            });

            if (session.UserAnsweringQuestion == null)
            {
                MarkCurrentQuestionAsComplete(session);

                session.UserSelectingQuestion = session.LastQuestionSelectedBy;
                session.Timer = new GameSessionTimer(GetTimeToDisplayCurrentQuestionAnswer(session));
                session.DisplayingCorrectAnswer = true;
                session.RequiresSave = true;

                await SendPartialUpdateAsync(sessionId, (state) => new
                {
                    state.UserAnsweringQuestion,
                    state.UserSelectingQuestion,
                    state.Timer,
                    state.Round,
                    state.DisplayingCorrectAnswer
                });
                return;
            }

            if (!value) session.WrongAnswers.Add(session.UserAnsweringQuestion.Value);

            var player = session.Players.First(x => x.Id == session.UserAnsweringQuestion.Value);
            player.CurrentScore += value ? session.CurrentQuestion.Price : (session.Rules.NoPenaltyForWrongAnswer ? 0 : -session.CurrentQuestion.Price);

            session.ShowmanDeciding = false;
            session.Timer = session.PreviousTimer;
            session.Timer?.Unpause();
            session.PreviousTimer = null;

            if (value || session.CurrentQuestion.IsSecretQuesiton || session.CurrentQuestion.IsAuction || session.WrongAnswers.Count == session.Players.Count)
            {
                MarkCurrentQuestionAsComplete(session);
                session.UserSelectingQuestion = value ? session.UserAnsweringQuestion : session.LastQuestionSelectedBy;
                session.WrongAnswers.Clear();
                session.Timer = new GameSessionTimer(GetTimeToDisplayCurrentQuestionAnswer(session));
                session.DisplayingCorrectAnswer = true;
            }

            session.UserAnsweringQuestion = null;
            session.RequiresSave = true;

            await SendPartialUpdateAsync(sessionId, (state) => new
            {
                state.Players,
                state.ShowmanDeciding,
                state.Timer,
                state.UserSelectingQuestion,
                state.UserAnsweringQuestion,
                state.Round,
                state.DisplayingCorrectAnswer,
                state.WrongAnswers
            });
        }

        public async Task SubmitBetAsync(Guid sessionId, GameSessionBetCommand bet)
        {
            var session = await LoadGameSessionAsync(sessionId);
            if (session == null || session.CurrentQuestion == null || session.PausedAt != null) return;

            if (session.UserMakingABet == null || session.UserMakingABet != bet.UserId) return;

            var player = session.Players.First(x => x.Id == bet.UserId);
            if (player.MustMakeABet && bet.IsPass) return;
            
            if (bet.IsFullSend)
            {
                if (player.CurrentScore < session.CurrentQuestion.Price && !player.MustMakeABet) return;

                player.BetPrice = player.CurrentScore;
                player.IsFullSend = true;
                session.CurrentQuestion.Price = player.MustMakeABet && player.CurrentScore < session.CurrentQuestion.NextBetPrice
                    ? session.CurrentQuestion.NextBetPrice
                    : player.CurrentScore;
            }
            else if (bet.IsPass)
            {
                player.PassOnBet = true;
            }
            else
            {
                if ((bet.Amount < session.CurrentQuestion.Price || bet.Amount > player.CurrentScore) && !player.MustMakeABet) return;

                player.BetPrice = bet.Amount;
                session.CurrentQuestion.Price = bet.Amount;
            }

            player.MustMakeABet = false;
            session.CurrentQuestion.NextBetPrice = session.CurrentQuestion.Price + 100;

            var usersWhoCanMakeABet = session.Players.Where(x => !x.IsDisconnected && x.CurrentScore >= session.CurrentQuestion.NextBetPrice && !x.PassOnBet).Select(x => x.Id).ToList();
            if (usersWhoCanMakeABet.Count == 0 || usersWhoCanMakeABet.Count == 1 && (usersWhoCanMakeABet[0] == bet.UserId))
            {
                var maxBet = session.Players.Where(x => x.BetPrice != null && !x.IsDisconnected).Max(x => x.BetPrice);
                var userMakingABet = session.Players.First(x => x.BetPrice == maxBet);

                session.UserMakingABet = null;
                session.Players.ForEach(x =>
                {
                    if (x.Id != userMakingABet.Id)
                    {
                        x.BetPrice = null;
                        x.IsFullSend = false;
                        x.MustMakeABet = false;
                    }
                });
                session.UserAnsweringQuestion = userMakingABet.Id;
            }
            else
            {
                var index = usersWhoCanMakeABet.IndexOf(session.UserMakingABet.Value);
                session.UserMakingABet = usersWhoCanMakeABet[(index + 1) % usersWhoCanMakeABet.Count];
            }

            session.Timer = session.UserMakingABet == null
                ? new GameSessionTimer(GetTimeToAnswerCurrentQuestion(session))
                : new GameSessionTimer(session.Rules.TimeToMakeABet);
            session.RequiresSave = true;

            await SendPartialUpdateAsync(sessionId, (state) => new
            {
                state.Players,
                state.UserMakingABet,
                state.Timer,
                state.BetPrice,
                state.UserAnsweringQuestion
            });
        }

        public async Task SelectNextRoundAsync(Guid sessionId, Guid userId)
        {
            var session = await LoadGameSessionAsync(sessionId);
            if (session == null || session.Showman.Id != userId || session.PausedAt != null) return;

            var currentRound = session.Rounds[session.CurrentRound - 1];
            if (currentRound.IsFinal) return;

            session.CurrentQuestion = null;
            session.UserAnsweringQuestion = null;
            session.UserMakingABet = null;
            session.UserSelectingPlayer = null;
            session.DisplayingCorrectAnswer = false;
            session.UserSelectingQuestion = null;

            session.PreviousTimer = null;
            session.Timer = new GameSessionTimer(3);
            session.PresentingRound = true;
            session.CurrentRound = session.CurrentRound + 1;

            var round = session.Rounds[session.CurrentRound - 1];
            if (round.IsFinal)
            {
                var players = session.Players.Where(x => x.CurrentScore > 0 && !x.IsDisconnected).OrderBy(x => x.CurrentScore).ToList();
                session.UserRemovingTheme = players[0].Id;
            }
            else
            {
                var minScore = session.Players.Min(x => x.CurrentScore);
                var eligiblePlayers = session.Players.Where(x => x.CurrentScore == minScore && !x.IsDisconnected).ToList();
                session.UserSelectingQuestion = eligiblePlayers[0].Id;
                session.LastQuestionSelectedBy = eligiblePlayers[0].Id;
            }

            session.RequiresSave = true;

            await SendGameStateAsync(sessionId);
        }

        public async Task RemoveThemeAsync(Guid sessionId, Guid themeId, Guid userId)
        {
            var session = await LoadGameSessionAsync(sessionId);
            if (session == null || session.PausedAt != null) return;

            if (session.UserRemovingTheme != userId) return;

            var round = session.Rounds[session.CurrentRound - 1];
            var theme = round.Themes.FirstOrDefault(x => x.Id == themeId);
            if (!round.IsFinal || theme == null) return;

            var player = session.Players.FirstOrDefault(x => x.Id == userId);
            if (player == null || player.CurrentScore <= 0) return;

            theme.IsRemoved = true;
            var availableThemes = round.Themes.Where(x => !x.IsRemoved).ToList();

            if (availableThemes.Count == 1)
            {
                session.UserRemovingTheme = null;
                session.CurrentQuestion = theme.Questions[0].ToCurrentQuestion(theme, userId);
                session.Timer = new GameSessionTimer(session.Rules.TimeToMakeABet);
                session.BettingOnFinalRound = true;
            }
            else
            {
                var players = session.Players.Where(x => x.CurrentScore > 0 && !x.IsDisconnected).ToList();
                var playerIndex = players.IndexOf(player);
                var nextIndex = (playerIndex + 1) % players.Count;
                session.UserRemovingTheme = players[nextIndex].Id;
                session.Timer = new GameSessionTimer(session.Rules.TimeToSelectFinalTheme);
            }

            session.RequiresSave = true;

            await SendPartialUpdateAsync(sessionId, (state) => new
            {
                state.UserRemovingTheme,
                state.CurrentQuestion,
                state.Timer,
                state.BettingOnFinalRound,
                state.Round
            });
        }

        public async Task SubmitFinaleBetAsync(Guid sessionId, GameSessionFinaleBetCommand command)
        {
            var session = await LoadGameSessionAsync(sessionId);
            if (session == null || session.PausedAt != null) return;

            var round = session.Rounds[session.CurrentRound - 1];
            if (!round.IsFinal) return;

            var player = session.Players.FirstOrDefault(x => x.Id == command.UserId);
            if (player == null || player.FinalRoundBet != null) return;

            player.FinalRoundBet = command.BetPrice < 1 ? 1 : command.BetPrice > player.CurrentScore ? player.CurrentScore : command.BetPrice;
            session.RequiresSave = true;

            var eligiblePlayers = session.Players.Where(x => x.CurrentScore > 0 && !x.IsDisconnected).ToList();
            var submittedPlayers = eligiblePlayers.Where(x => x.FinalRoundBet != null && !x.IsDisconnected).ToList();
            await SendPartialUpdateAsync(sessionId, (state) => new
            {
                state.Players
            });
            if (eligiblePlayers.Count == submittedPlayers.Count)
            {
                await TransitionToSubmittingFinaleAnswersAsync(session);
            }
        }

        public async Task SubmitFinaleAnswerAsync(Guid sessionId, GameSessionFinaleAnswerCommand answer)
        {
            var session = await LoadGameSessionAsync(sessionId);
            if (session == null || session.PausedAt != null) return;

            var round = session.Rounds[session.CurrentRound - 1];
            if (!round.IsFinal) return;

            var player = session.Players.FirstOrDefault(x => x.Id == answer.UserId);
            if (player == null || !string.IsNullOrEmpty(player.FinalRoundAnswer)) return;

            player.FinalRoundAnswer = answer.Answer;
            session.RequiresSave = true;

            var eligiblePlayers = session.Players.Where(x => x.CurrentScore > 0 && !x.IsDisconnected).ToList();
            var submittedPlayers = eligiblePlayers.Where(x => !string.IsNullOrEmpty(x.FinalRoundAnswer) && !x.IsDisconnected).ToList();

            await SendPartialUpdateAsync(sessionId, (state) => new
            {
                state.Players
            });
            if (eligiblePlayers.Count == submittedPlayers.Count)
            {
                await TransitionToCheckingFinaleAnswers(session);
            }
        }

        public async Task SkipQuestionAsync(Guid sessionId, Guid userId)
        {
            var session = await LoadGameSessionAsync(sessionId);
            if (session == null || session.PausedAt != null || session.CurrentQuestion == null) return;

            if (session.Showman.Id != userId) return;

            session.UserAnsweringQuestion = null;
            await SubmitAnswerCorrectnessAsync(sessionId, userId, false);
        }

        public async Task ChangePlayerScoreAsync(Guid sessionId, ChangePlayerScoreCommand command)
        {
            var session = await LoadGameSessionAsync(sessionId);
            if (session == null) return;

            if (session.Showman.Id != command.UserId) return;

            var player = session.Players.FirstOrDefault(x => x.Id == command.PlayerId);
            if (player == null) return;

            player.CurrentScore = command.Score;
            session.RequiresSave = true;

            await SendPartialUpdateAsync(sessionId, (state) => new
            {
                state.Players
            });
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

            entity.FinishedOn = session.FinishedOn;
            entity.SessionJson = JsonConvert.SerializeObject(session);
            await _myGameContext.SaveChangesAsync();
        }

        private async Task SendMessageToSession(Guid sessionId, string methodName, object value)
        {
            await _sessionHub.Clients.Groups(sessionId.ToString()).SendAsync(methodName, value);
        }

        private async Task SelectRandomEligiblePlayer(GameSession session)
        {
            var minScore = session.Players.Where(x => !x.IsDisconnected).Min(x => x.CurrentScore);
            var eligiblePlayers = session.Players.Where(x => x.CurrentScore == minScore && !x.IsDisconnected).ToList();
            var player = eligiblePlayers[_random.Next(eligiblePlayers.Count)];
            await SelectPlayerAsync(session.Id, player.Id, session.Showman.Id);
        }

        private async Task TransitionToSubmittingFinaleAnswersAsync(GameSession session)
        {
            session.BettingOnFinalRound = false;
            session.AnsweringFinalRound = true;
            session.UserRemovingTheme = null;
            session.Timer = new GameSessionTimer(session.Rules.TimeToThinkOnFinalQuestion);
            session.RequiresSave = true;

            await SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.AnsweringFinalRound,
                state.UserRemovingTheme,
                state.Timer,
                state.BettingOnFinalRound
            });
        }

        private async Task TransitionToCheckingFinaleAnswers(GameSession session)
        {
            session.AnsweringFinalRound = false;
            session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion);
            session.UserAwaitingFinaleDecision = GetNextFinaleUser(session);
            session.RequiresSave = true;

            await SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.AnsweringFinalRound,
                state.Timer,
                state.UserAwaitingFinaleDecision,
                state.Players
            });
        }

        private static Guid? GetNextFinaleUser(GameSession session)
        {
            var players = session.Players.Where(x => x.CurrentScore > 0 && !x.DecisionTakenInFinale && !x.IsDisconnected).ToList();
            if (!players.Any()) return null;

            players[0].DecisionTakenInFinale = true;
            return players[0].Id;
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

        private static int GetTimeToAnswerCurrentQuestion(GameSession session)
        {
            if (session.CurrentQuestion?.QuestionContentLength != null && session.CurrentQuestion.QuestionContentLength > session.Rules.TimeToAnswerQuestion)
            {
                return session.CurrentQuestion.QuestionContentLength.Value;
            }

            return session.Rules.TimeToAnswerQuestion;
        }

        private static int GetTimeToDisplayCurrentQuestionAnswer(GameSession session)
        {
            if (session.CurrentQuestion?.AnswerContentLength != null && session.CurrentQuestion.AnswerContentLength > 3)
            {
                return session.CurrentQuestion.AnswerContentLength.Value;
            }

            return 3;
        }
    }
}
