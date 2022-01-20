using MyGame.Api.Commands;
using MyGame.Api.Models;
using MyGame.Api.Operations;
using MyGame.Api.Services;

namespace MyGame.Api.Actions
{
    public class SubmitPlayerBetAction : IGameAction
    {
        public bool CanBePerformed(GameSession session)
        {
            return session.CurrentQuestion != null &&
                session.UserMakingABet != null;
        }

        public async Task ExecuteAsync(GameSession session, IGameCoordinator coordinator)
        {
            var command = new GameSessionBetCommand
            {
                UserId = session.UserMakingABet.Value
            };

            var player = session.Players.FirstOrDefault(x => x.Id == command.UserId);
            if (player == null) return;

            if (player.MustMakeABet)
            {
                command.Amount = session.CurrentQuestion.NextBetPrice;
            }
            else
            {
                command.IsPass = true;
            }

            await coordinator.ExecuteOperationAsync(session.Id, new SubmitBetOperation(command));
        }
    }
}
