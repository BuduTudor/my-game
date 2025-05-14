using Mediator;
using MyGame.Security.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Actions;

public class SubmitPlayerBetLogicAction : IGameLogicAction
{
    public bool CanBePerformed(GameSession session)
    {
        return session is { CurrentQuestion: not null, UserMakingABet: not null };
    }

    public async ValueTask<Unit> ExecuteAsync(IMediator mediator, GameSession session, CancellationToken cancellationToken = default)
    {
        var player = session.Players.FirstOrDefault(x => x.Id == session.UserMakingABet!.Value);
        if (player == null) return Unit.Value;

        using (new UserImpersonator(session.GetImpersonatedUser(session.UserMakingABet!.Value)))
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

            return await mediator.Send(command, cancellationToken);
        }
    }
}
