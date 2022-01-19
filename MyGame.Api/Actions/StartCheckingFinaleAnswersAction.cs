using MyGame.Api.Models;
using MyGame.Api.Operations;
using MyGame.Api.Services;

namespace MyGame.Api.Actions
{
    public class StartCheckingFinaleAnswersAction : IGameAction
    {
        public bool CanBePerformed(GameSession session)
        {
            return session.IsFinalRound &&
                session.AnsweringFinalRound;
        }

        public async Task ExecuteAsync(GameSession session, IGameCoordinator coordinator)
        {
            var players = session.Players.Where(x => x.CurrentScore > 0 && !x.IsDisconnected && string.IsNullOrWhiteSpace(x.FinalRoundAnswer)).ToList();
            foreach (var player in players)
            {
                player.FinalRoundAnswer = "No Answer";
            }
            await coordinator.ExecuteOperationAsync(session.Id, new StartCheckingFinaleAnswersOperation());
        }
    }
}
