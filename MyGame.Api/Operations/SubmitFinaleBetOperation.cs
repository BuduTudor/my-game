using MyGame.Api.Commands;
using MyGame.Api.DataAccess;
using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Operations
{
    public class SubmitFinaleBetOperation : IGameSessionOperation
    {
        public SubmitFinaleBetOperation(GameSessionFinaleBetCommand command)
        {
            Command = command;
        }

        public GameSessionFinaleBetCommand Command { get; }

        public async Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator)
        {
            if (session.PausedAt != null) return;

            var round = session.Rounds[session.CurrentRound - 1];
            if (!round.IsFinal) return;

            var player = session.Players.FirstOrDefault(x => x.Id == Command.UserId);
            if (player == null || player.FinalRoundBet != null || player.CurrentScore <= 0) return;

            player.FinalRoundBet = Command.BetPrice < 1 ? 1 : Command.BetPrice > player.CurrentScore ? player.CurrentScore : Command.BetPrice;
            player.BetHidden = true;
            session.RequiresSave = true;

            await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.Players
            });

            var eligiblePlayers = session.Players.Where(x => x.CurrentScore > 0 && !x.IsDisconnected).ToList();
            var submittedPlayers = eligiblePlayers.Where(x => x.FinalRoundBet != null && !x.IsDisconnected).ToList();
            if (eligiblePlayers.Count == submittedPlayers.Count)
            {
                await coordinator.ExecuteOperationAsync(session.Id, new StartCollectingFinaleAnswersOperation());
            }
        }
    }
}
