using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Operations;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.Actions;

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
            UserId = session.UserMakingABet!.Value
        };

        var player = session.Players.FirstOrDefault(x => x.Id == command.UserId);
        if (player == null) return;

        if (player.MustMakeABet)
        {
            command.Amount = session.CurrentQuestion!.NextBetPrice;
        }
        else
        {
            command.IsPass = true;
        }

        await coordinator
            .ExecuteOperationAsync(session.Id, new SubmitBetOperation(command));
    }
}
