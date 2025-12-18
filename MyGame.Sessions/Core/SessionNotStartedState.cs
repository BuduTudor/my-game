using Mediator;

namespace MyGame.Sessions.Core;

public class SessionNotStartedState : ISessionState
{
    public void HandleCommand(ICommand command)
    {
    }

    public void HandleTick()
    {
    }
}