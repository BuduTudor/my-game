using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class ChangeUserReadinessCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender,
    IUserContext userContext) : ICommandHandler<ChangeUserReadinessCommand>
{
    public async ValueTask<Unit> Handle(ChangeUserReadinessCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session == null) return Unit.Value;
        
        var player = session.Players.FirstOrDefault(x => x.Id == userContext.Id);
        if (player == null) return Unit.Value;
        
        player.IsReady = !player.IsReady;
        session.RequiresSave = true;

        await gameStateSender.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.Players
        });

        return Unit.Value;
        // if (session.Players.All(x => x.IsReady))
        // {
        //     await coordinator.ExecuteOperationAsync(session.Id, new StartGameOperation(UserId));
        // }
    }
}