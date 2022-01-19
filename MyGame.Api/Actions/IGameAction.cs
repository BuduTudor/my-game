using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Actions
{
    public interface IGameAction
    {
        bool CanBePerformed(GameSession session);
        Task ExecuteAsync(GameSession session, IGameCoordinator coordinator);
    }
}
