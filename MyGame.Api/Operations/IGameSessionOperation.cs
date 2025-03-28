using MyGame.Api.Models;
using MyGame.Api.Services;
using MyGame.Database;

namespace MyGame.Api.Operations;

public interface IGameSessionOperation
{
    Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator);
}
