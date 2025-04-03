using MyGame.Database;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.Operations;

public class ChangeUserReadinessOperation : IGameSessionOperation
{
    public ChangeUserReadinessOperation(Guid userId)
    {
        UserId = userId;
    }

    public Guid UserId { get; }

    public async Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator)
    {
        if (session.IsStarted) return;

        var player = session.Players.FirstOrDefault(x => x.Id == UserId);
        if (player == null) return;

        player.IsReady = !player.IsReady;
        session.RequiresSave = true;

        await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.Players
        });

        if (session.Players.All(x => x.IsReady))
        {
            await coordinator.ExecuteOperationAsync(session.Id, new StartGameOperation(UserId));
        }
    }
}
