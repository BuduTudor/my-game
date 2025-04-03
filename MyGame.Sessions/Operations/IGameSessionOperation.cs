using MyGame.Database;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.Operations;

public interface IGameSessionOperation
{
    Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator);
}
