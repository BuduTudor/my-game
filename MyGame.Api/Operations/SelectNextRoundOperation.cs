using MyGame.Api.DataAccess;
using MyGame.Api.Extensions;
using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Operations
{
    public class SelectNextRoundOperation : IGameSessionOperation
    {
        public SelectNextRoundOperation(Guid userId)
        {
            UserId = userId;
        }

        public Guid UserId { get; }

        public async Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator)
        {
            if (session.Showman.Id != UserId || session.PausedAt != null) return;

            var currentRound = session.Rounds[session.CurrentRound - 1];
            if (currentRound.IsFinal) return;

            session.Players.ForEach(x =>
            {
                x.BetPrice = null;
                x.IsFullSend = false;
                x.MustFullSend = false;
                x.MustMakeABet = false;
                x.PassOnBet = false;
            });

            session.CurrentQuestion = null;
            session.UserAnsweringQuestion = null;
            session.UserMakingABet = null;
            session.UserSelectingPlayer = null;
            session.DisplayingCorrectAnswer = false;
            session.UserSelectingQuestion = null;

            session.PreviousTimer = null;
            session.Timer = new GameSessionTimer(8);
            session.PresentingRound = true;
            session.CurrentRound = session.CurrentRound + 1;

            var round = session.Rounds[session.CurrentRound - 1];
            var availableThemes = round.Themes.Where(x => !x.IsRemoved).ToList();
            if (round.IsFinal && availableThemes.Count > 1)
            {
                var players = session.Players.Where(x => x.CurrentScore > 0 && !x.IsDisconnected).OrderBy(x => x.CurrentScore).ToList();
                if (!players.Any())
                {
                    players.Where(x => !x.IsDisconnected).ToList().ForEach(x => x.CurrentScore = 1);
                }
                players = session.Players.Where(x => x.CurrentScore > 0 && !x.IsDisconnected).OrderBy(x => x.CurrentScore).ToList();
                if (players.Any())
                {
                    session.UserRemovingTheme = players.Any() ? players[0].Id : session.Showman.Id;
                    session.Timer = new GameSessionTimer(3);
                }
                else
                {
                    session.FinishedOn = DateTime.UtcNow;
                }
            }
            else if (round.IsFinal && availableThemes.Count == 1)
            {
                session.UserRemovingTheme = null;
                session.CurrentQuestion = availableThemes[0].Questions[0].ToCurrentQuestion(availableThemes[0], UserId);
                session.Timer = new GameSessionTimer(session.Rules.TimeToMakeABet);
                session.BettingOnFinalRound = true;
            }
            else
            {
                var players = session.Players.Where(x => !x.IsDisconnected).ToList();
                if (players.Any())
                {
                    var minScore = players.Min(x => x.CurrentScore);
                    var eligiblePlayers = players.Where(x => x.CurrentScore == minScore).ToList();
                    session.UserSelectingQuestion = eligiblePlayers[0].Id;
                    session.LastQuestionSelectedBy = eligiblePlayers[0].Id;
                }
            }

            session.RequiresSave = true;

            await coordinator.SendGameStateAsync(session.Id);
        }
    }
}
