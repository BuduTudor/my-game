using System.Security.Cryptography;
using Mediator;
using MyGame.Security.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.GameLogicCommands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class SelectRandomEligiblePlayerCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IMediator mediator) : ICommandHandler<SelectRandomEligiblePlayerCommand>
{
    public async ValueTask<Unit> Handle(SelectRandomEligiblePlayerCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session == null) return Unit.Value;
        var possibleSelections = session
            .Players
            .Where(x => !x.IsDisconnected)
            .Where(x => command.ExcludedPlayer == null || x.Id != command.ExcludedPlayer.Value)
            .ToList();

        if (possibleSelections.Count == 0) return Unit.Value;

        var minScore = possibleSelections.Min(x => x.CurrentScore);
        var eligiblePlayers = possibleSelections.Where(x => x.CurrentScore == minScore).ToList();
        var player = eligiblePlayers[RandomNumberGenerator.GetInt32(0, eligiblePlayers.Count)];
        using (new UserImpersonator(session.GetImpersonatedUser(session.Showman.Id)))
        {
            return await mediator.Send(new SelectPlayerCommand(session.Id, player.Id), cancellationToken);
        }
    }
}