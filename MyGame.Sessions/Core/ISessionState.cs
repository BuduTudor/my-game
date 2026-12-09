using Mediator;
using MyGame.Security.Contracts.Services;

namespace MyGame.Sessions.Core;

public interface ISessionState
{
    object? HandleCommand(Session session, object command, IUserContext userContext);
    void HandleTick(Session session);
}