using Mediator;

namespace MyGame.Sessions.Core;

public interface ISessionState
{
    void HandleCommand(ICommand command);
    void HandleTick();
}