using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;

namespace MyGame.Sessions.Core;

public abstract class CommonSessionState : ISessionState
{
    public void HandleCommand(Session session, ICommand command, IUserContext userContext)
    {
        if (command is PauseGameCommand)
        {
            
        }
        else
        {
            HandleStateSpecificCommand(session, command, userContext);
        }
    }

    protected virtual void HandleStateSpecificCommand(Session session, ICommand command, IUserContext userContext)
    {
        
    }

    public abstract void HandleTick(Session session);
}