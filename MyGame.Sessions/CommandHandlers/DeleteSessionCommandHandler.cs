using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class DeleteSessionCommandHandler(IDbContextFactory<MyGameContext> contextFactory, IGameSessionStorage gameSessionStorage) : ICommandHandler<DeleteSessionCommand>
{
    public async ValueTask<Unit> Handle(DeleteSessionCommand command, CancellationToken cancellationToken)
    {
        gameSessionStorage.Delete(command.SessionId);

        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var session = await context
            .Sessions
            .Where(x => x.Id == command.SessionId)
            .FirstOrDefaultAsync(cancellationToken);
        if (session == null) return Unit.Value;

        context.Remove(session);

        await context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
