using MyGame.Api.Models;
using MyGame.Api.Operations;
using MyGame.Api.Services;

namespace MyGame.Api.Actions
{
    public class StartCollectingFinaleAnswersAction : IGameAction
    {
        public bool CanBePerformed(GameSession session)
        {
            return session.IsFinalRound &&
                session.BettingOnFinalRound;
        }

        public async Task ExecuteAsync(GameSession session, IGameCoordinator coordinator)
        {
            var players = session.Players.Where(x => x.CurrentScore > 0 && !x.IsDisconnected && x.FinalRoundBet == null).ToList();
            foreach (var player in players)
            {
                player.FinalRoundBet = player.CurrentScore;
            }
            await coordinator.ExecuteOperationAsync(session.Id, new StartCollectingFinaleAnswersOperation());
        }
    }
}
