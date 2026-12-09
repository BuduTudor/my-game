using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using MyGame.Security.Contracts.Extensions;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;

namespace MyGame.Sessions.Hubs;

[Authorize]
public class SessionHub(
    ILogger<SessionHub> logger,
    IUserContext userContext,
    IMediator mediator)
    : Hub
{
    private Guid? _sessionId;

    public async Task<JoinSessionResult> JoinSession(Guid sessionId)
    {
        ICommand<JoinSessionResult> command = new JoinSessionCommand(sessionId);
        var result = await mediator.Send(command);

        if (!result.Successful) return result;
        
        logger.LogInformation("User {UserId} connected to session {SessionId}", userContext.Id, sessionId);
        
        await Groups.AddToGroupAsync(Context.ConnectionId, sessionId.ToString());

        _sessionId = sessionId;
        return result;
    }

    public async Task<object> Hello()
    {
        return new
        {
            Message = "World"
        };
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var sessionId = _sessionId;
        var id = Context.User?.GetId();
        if (sessionId == null || id == null)
        {
            await base.OnDisconnectedAsync(exception);
            return;
        }

        await mediator.Send(new AddSessionCommand(sessionId.Value, new DisconnectUserCommand(sessionId.Value, id.Value)));

        await base.OnDisconnectedAsync(exception);
    }
}
