using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class ChangePlayerScoreCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender,
    IUserContext userContext) : ICommandHandler<ChangePlayerScoreCommand>
{
    public async ValueTask<Unit> Handle(ChangePlayerScoreCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session == null || session.Showman.Id != userContext.Id) return Unit.Value;

        var player = session.Players.FirstOrDefault(x => x.Id == command.PlayerId);
        if (player == null) return Unit.Value;

        player.CurrentScore = command.Score;
        session.RequiresSave = true;

        await gameStateSender.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.Players
        });

        return Unit.Value;
    }
}
