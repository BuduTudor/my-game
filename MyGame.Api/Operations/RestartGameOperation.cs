using MyGame.Api.DataAccess;
using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Operations
{
    public class RestartGameOperation : IGameSessionOperation
    {
        public RestartGameOperation(Guid userId)
        {
            UserId = userId;
        }

        public Guid UserId { get; }

        public async Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator)
        {
            if (session.Showman.Id != UserId) return;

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
            session.BettingOnFinalRound = false;
            session.DisplayingSponsoredMessage = false;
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
                x.CurrentScore = 4000;
                x.IsReady = false;
                x.IsFullSend = false;
                x.MustFullSend = false;
                x.BetPrice = null;
                x.BetHidden = false;
                x.PassOnBet = false;
                x.FinalRoundBet = null;
                x.FinalRoundAnswer = null;
                x.DecisionTakenInFinale = false;
            });
            session.RequiresSave = true;

            await coordinator.SendGameStateAsync(session.Id);
        }
    }
}
