using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class AddPlayerCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender,
    IUserContext userContext) : ICommandHandler<AddPlayerCommand>
{
    public async ValueTask<Unit> Handle(AddPlayerCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session == null || session.Showman.Id != userContext.Id || session.MaximumNumberOfPlayers >= 8)
            return Unit.Value;

        ++session.MaximumNumberOfPlayers;
        session.RequiresSave = true;

        await gameStateSender.SendPartialUpdateAsync(session.Id, state => new
        {
            state.MaximumNumberOfPlayers
        });

        return Unit.Value;
    }
}