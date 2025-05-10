using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class DeleteSessionCommandHandler(MyGameContext myGameContext, IGameSessionStorage gameSessionStorage) : ICommandHandler<DeleteSessionCommand>
{
    public async ValueTask<Unit> Handle(DeleteSessionCommand command, CancellationToken cancellationToken)
    {
        gameSessionStorage.Delete(command.SessionId);

        var session = await myGameContext
            .Sessions
            .Where(x => x.Id == command.SessionId)
            .FirstOrDefaultAsync(cancellationToken);
        if (session == null) return Unit.Value;

        myGameContext.Remove(session);

        await myGameContext.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
