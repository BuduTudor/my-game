using MyGame.Database;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.Operations;

public class ChangePlayerScoreOperation : IGameSessionOperation
{
    public ChangePlayerScoreOperation(ChangePlayerScoreCommand command)
    {
        Command = command;
    }

    public ChangePlayerScoreCommand Command { get; }

    public async Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator)
    {
        if (session.Showman.Id != Command.UserId) return;

        var player = session.Players.FirstOrDefault(x => x.Id == Command.PlayerId);
        if (player == null) return;

        player.CurrentScore = Command.Score;
        session.RequiresSave = true;

        await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.Players
        });
    }
}
