using Mediator;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Actions;

public interface IGameLogicAction
{
    bool CanBePerformed(GameSession session);
    ValueTask<Unit> ExecuteAsync(IMediator mediator, GameSession session, CancellationToken cancellationToken = default);
}
