using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;

namespace MyGame.Sessions.Core;

public class SelectingPlayerState : CommonSessionState
{
    public SelectingPlayerState()
    {
        
    }

    protected override void HandleStateSpecificCommand(Session session, ICommand command, IUserContext userContext)
    {
        if (command is SelectPlayerCommand selectPlayerCommand)
        {
            if (!session.CanExecuteAction(userContext.Id)) return;

            session.GameState.NextActionExecutedBy = selectPlayerCommand.PlayerId;
        }
    }

    public override void HandleTick(Session session)
    {
    }
}