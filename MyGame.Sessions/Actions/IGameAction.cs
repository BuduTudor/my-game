using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.Actions;

internal interface IGameAction
{
    bool CanBePerformed(GameSession session);
    Task ExecuteAsync(GameSession session, IGameCoordinator coordinator);
}
