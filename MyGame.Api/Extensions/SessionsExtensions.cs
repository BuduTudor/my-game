using MyGame.Api.Entities;
using MyGame.Api.Models;

namespace MyGame.Api.Extensions
{
    public static class SessionsExtensions
    {
        public static SessionListInfo ToSessionListInfo(this SessionEntity session, Guid userId)
        {
            var gameSession = session.Session;

            return new SessionListInfo
            {
                Id = session.Id,
                CreatedOn = session.CreatedOn,
                FinishedOn = session.FinishedOn,
                Name = session.Name,
                CanJoin = session.FinishedOn == null &&
                    (
                        gameSession.Showman.Id == userId ||
                        gameSession.Players.Count < gameSession.MaximumNumberOfPlayers ||
                        gameSession.Players.Any(x => x.Id == userId)
                    )
            };
        }

        public static GameState ToGameState(this GameSession session)
        {
            var round = session.Rounds.ElementAt(session.CurrentRound - 1);

            var state = new GameState
            {
                Showman = new GameStateParticipant
                {
                    Id = session.Showman.Id,
                    CurrentScore = 0,
                    IsDisconnected = session.Showman.IsDisconnected,
                    IsReady = session.Showman.IsReady,
                    NickName = session.Showman.NickName
                },
                IsStarted = session.IsStarted,
                IsPaused = session.PausedAt != null,
                Round = new GameStateRound
                {
                    Name = round.Name,
                    Index = round.Index,
                    IsFinal = round.IsFinal,
                    Themes = round.Themes.Select(x => new GameStateRoundTheme
                    {
                        Name = x.Name,
                        Questions = x.Questions.Select(x => new GameStateRoundThemeQuestion
                        {
                            Id = x.Id,
                            IsComplete = x.IsComplete,
                            Price = x.Price
                        }).ToList()
                    }).ToList()
                },
                CurrentRound = session.CurrentRound,
                TotalRounds = session.Rounds.Count,
                Players = session.Players.Select(x => new GameStateParticipant
                {
                    Id = x.Id,
                    NickName = x.NickName,
                    IsDisconnected = x.IsDisconnected,
                    IsReady = x.IsReady,
                    CurrentScore = x.CurrentScore,
                    IsFullSend = x.IsFullSend,
                    BetPrice = x.BetPrice,
                    MustMakeABet = x.MustMakeABet
                }).ToList(),
                WrongAnswers = session.WrongAnswers.ToList(),
                MaximumNumberOfPlayers = session.MaximumNumberOfPlayers,
                CurrentQuestion = session.CurrentQuestion != null
                    ? new GameStateQuestionContent
                    {
                        Id = session.CurrentQuestion.Id,
                        QuestionContent = session.CurrentQuestion.QuestionContent,
                        AnswerContent = session.CurrentQuestion.AnswerContent,
                        AnswerMediaType = session.CurrentQuestion.AnswerMediaType?.ToString(),
                        QuestionMediaType = session.CurrentQuestion.QuestionMediaType?.ToString(),
                        Answer = session.CurrentQuestion.Answer,
                        Price = session.CurrentQuestion.Price,
                        ThemeName = session.CurrentQuestion.ThemeName
                    } : null,
                Timer = session.Timer != null
                    ? new GameStateTimer
                    {
                        TimeRemaining = session.PausedAt != null ? session.Timer.TimeRemaining : session.Timer.TimeRemaining - (DateTime.UtcNow - session.Timer.StartedAt).TotalMilliseconds,
                        TotalTime = session.Timer.TotalTime
                    } : null,
                PresentingRound = session.PresentingRound,
                UserSelectingPlayer = session.UserSelectingPlayer,
                UserSelectingQuestion = session.UserSelectingQuestion,
                UserAnsweringQuestion = session.UserAnsweringQuestion,
                ShowmanDeciding = session.ShowmanDeciding,
                DisplayingCorrectAnswer = session.DisplayingCorrectAnswer,
                UserMakingABet = session.UserMakingABet,
                BetPrice = session.CurrentQuestion?.NextBetPrice
            };

            var maximumNumberOfQuestions = state.Round.Themes.Max(x => x.Questions.Count);
            foreach (var theme in state.Round.Themes)
            {
                for (var i = theme.Questions.Count; i < maximumNumberOfQuestions; ++i)
                {
                    theme.Questions.Add(new GameStateRoundThemeQuestion { Id = null, Price = null });
                }
            }

            return state;
        }

        public static GameStateParticipantAvatar ToParticipantAvatar(this GameSessionParticipant participant)
        {
            return new GameStateParticipantAvatar
            {
                Id = participant.Id,
                Avatar = participant.Avatar,
            };
        }
    }
}
