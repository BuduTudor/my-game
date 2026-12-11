using Mediator;
using MyGame.Infrastructure.Exceptions;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Core;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class AddSessionCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IUserContext userContext) : ICommandHandler<AddSessionCommand>
{
    public async ValueTask<Unit> Handle(AddSessionCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId)
            ?? throw new NotFoundException(command.SessionId);

        await session.Commands.Writer.WriteAsync(SessionCommandEnvelope.Create(command.Command, userContext), cancellationToken);

        return Unit.Value;
    }
}
