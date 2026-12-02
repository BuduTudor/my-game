using Mediator;
using MyGame.Security.Contracts.Services;

namespace MyGame.Sessions.Core;

public interface ISessionState
{
    void HandleCommand(Session session, ICommand command, IUserContext userContext);
    void HandleTick(Session session);
}