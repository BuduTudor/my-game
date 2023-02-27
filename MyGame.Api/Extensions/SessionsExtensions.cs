using MyGame.Api.Entities;
using MyGame.Api.Models;

namespace MyGame.Api.Extensions
{
    public static class SessionsExtensions
    {
        public static SessionListInfo ToSessionListInfo(this SessionEntity session, Guid userId)
        {
            return new SessionListInfo
            {
                Id = session.Id,
                Name = session.Name,
                CreatedOn = session.CreatedOn,
                FinishedOn = session.FinishedOn,
                MaximumNumberOfPlayers = session.MaximumNumberOfPlayers,
                CurrentRound = session.CurrentRound,
                TotalRounds = session.TotalRounds,
                Showman = session.Showman.DisplayName,
                Players = session.Players.Select(x => x.DisplayName).ToList(),
                CanJoin = session.FinishedOn == null &&
                    (
                        session.ShowmanId == userId ||
                        session.Players.Count < session.MaximumNumberOfPlayers ||
                        session.Players.Any(x => x.Id == userId)
                    )
            };
        }

        public static GameState ToGameState(this GameSession session)
        {
            var round = session.Rounds.ElementAt(session.CurrentRound - 1);

            var state = new GameState
            {
                Id = session.Id,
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
                IsFinished = session.FinishedOn != null,
                Round = new GameStateRound
                {
                    Name = round.Name,
                    Index = round.Index,
                    IsFinal = round.IsFinal,
                    Themes = round.Themes.Select(x => new GameStateRoundTheme
                    {
                        Id = x.Id,
                        Name = x.Name,
                        IsRemoved = x.IsRemoved,
                        Questions = x.Questions.Select(x => new GameStateRoundThemeQuestion
                        {
                            Id = x.Id,
                            IsComplete = x.IsComplete,
                            Price = x.DisplayPrice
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
                    PassOnBet = x.PassOnBet,
                    MustFullSend = x.MustFullSend,
                    BetPrice = !round.IsFinal ? x.BetPrice : x.FinalRoundBet,
                    BetHidden = x.BetHidden,
                    MustMakeABet = x.MustMakeABet,
                    Answer = x.FinalRoundAnswer
                }).ToList(),
                MaximumNumberOfPlayers = session.MaximumNumberOfPlayers,
                CurrentQuestion = session.CurrentQuestion != null
                    ? new GameStateQuestionContent
                    {
                        Id = session.CurrentQuestion.Id,

                        QuestionParts = session.CurrentQuestion.QuestionParts.Select(x => new GameStateQuestionMediaPart
                        {
                            Content = x.Content,
                            MediaType = x.MediaType.ToString()
                        }).ToList(),
                        AnswerParts = session.CurrentQuestion.AnswerParts.Select(x => new GameStateQuestionMediaPart
                        {
                            Content = x.Content,
                            MediaType = x.MediaType.ToString()
                        }).ToList(),
                        Answer = session.CurrentQuestion.Answer,
                        Price = session.CurrentQuestion.Price,
                        ThemeName = session.CurrentQuestion.SecretQuestionTheme ?? session.CurrentQuestion.ThemeName,
                        IsSpecial = session.CurrentQuestion.IsSponsored || session.CurrentQuestion.IsAuction || session.CurrentQuestion.IsSecretQuestion,
                        Comments = session.CurrentQuestion.Comments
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
                DisplayingSponsoredMessage = session.DisplayingSponsoredMessage,
                UserMakingABet = session.UserMakingABet,
                BetPrice = session.CurrentQuestion?.NextBetPrice ?? session.CurrentQuestion?.Price,
                UserRemovingTheme = session.UserRemovingTheme,
                AnsweringFinalRound = session.AnsweringFinalRound,
                BettingOnFinalRound = session.BettingOnFinalRound,
                UserAwaitingFinaleDecision = session.UserAwaitingFinaleDecision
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

        public static GameSessionCurrentQuestion ToCurrentQuestion(this GameSessionQuestion question, GameSessionTheme theme, Guid userId)
        {
            return new GameSessionCurrentQuestion
            {
                Id = question.Id,
                QuestionParts = question.QuestionParts.ToList(),
                AnswerParts = question.AnswerParts,
                SelectedBy = userId,
                Price = question.Price,
                Answer = question.Answer,
                ThemeName = theme.Name,
                IsSecretQuestion = question.IsSecretQuestion,
                SecretQuestionTheme = question.SecretQuestionTheme,
                Comments = question.Comments ?? theme.Comments,
                IsAuction = question.IsAuction,
                IsSponsored = question.IsSponsored
            };
        }
    }
}
