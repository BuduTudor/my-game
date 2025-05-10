using MyGame.Security.Contracts.Services;
using MyGame.Security.Services;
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
        var player = session.Players.FirstOrDefault(x => x.Id == session.UserMakingABet!.Value);
        if (player == null) return;

        using (new UserImpersonator(new(player.Id, player.NickName)))
        {
            var command = new SubmitBetCommand
            {
                SessionId = session.Id,
            };

            if (player.MustMakeABet)
            {
                command.Amount = session.CurrentQuestion!.NextBetPrice;
            }
            else
            {
                command.IsPass = true;
            }

            await coordinator.ExecuteCommandAsync(command);
        }
    }
}
