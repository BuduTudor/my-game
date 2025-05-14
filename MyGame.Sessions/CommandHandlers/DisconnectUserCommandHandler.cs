using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class DisconnectUserCommandHandler(
    MyGameContext myGameContext,
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender): ICommandHandler<DisconnectUserCommand>
{
    public async ValueTask<Unit> Handle(DisconnectUserCommand command, CancellationToken cancellationToken)
    {
        var sessionIds = await myGameContext
            .Sessions
            .Where(x => x.FinishedOn == null)
            .Where(x => x.ShowmanId == command.UserId || x.Players.Any(y => y.Id == command.UserId))
            .Select(x => x.Id)
            .ToArrayAsync(cancellationToken);

        foreach (var sessionId in sessionIds)
        {
            var session = gameSessionStorage.Get(sessionId);
            if (session == null) continue;

            var player = session.Players.FirstOrDefault(x => x.Id == command.UserId);
            if (player != null)
            {
                player.IsDisconnected = true;
            }

            if (session.Showman.Id == command.UserId)
            {
                session.Showman.IsDisconnected = true;
            }
            session.RequiresSave = true;

            await gameStateSender.SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.Players,
                state.Showman
            });
        }
        
        return Unit.Value;
    }
}