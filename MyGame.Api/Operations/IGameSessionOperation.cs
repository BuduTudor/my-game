using MyGame.Api.DataAccess;
using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Operations
{
    public interface IGameSessionOperation
    {
        Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator);
    }
}
