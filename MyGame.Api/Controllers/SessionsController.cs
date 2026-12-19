using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Queries;
using MyGame.Sessions.Contracts.Responses;

namespace MyGame.Api.Controllers;

[Route("api/sessions")]
[ApiController]
[Authorize]
public class SessionsController(IMediator mediator)
    : ApiControllerBase(mediator)
{
    [HttpPost]
    public async Task<ActionResult<Guid>> CreateSession([FromBody] CreateGameSessionCommand command, CancellationToken cancellationToken = default)
    {
        return await Mediator.Send(command, cancellationToken);
    }

    [HttpGet]
    public async Task<ActionResult<ICollection<SessionListItem>>> GetSessions(CancellationToken cancellationToken = default)
    {
        return await Mediator.Send(new GetActiveSessionsListQuery(), cancellationToken);
    }
    
    [HttpGet("{sessionId:guid}")]
    public async Task<ActionResult<SessionDetails?>> GetSession(Guid sessionId, CancellationToken cancellationToken = default)
    {
        return await Mediator.Send(new GetSessionDetailsQuery(sessionId), cancellationToken);
    }

    [HttpGet("{sessionId:guid}/statistics")]
    public async Task<ActionResult<SessionStatistics?>> GetSessionStatistics(Guid sessionId, CancellationToken cancellationToken = default)
    {
        return await Mediator.Send(new GetSessionStatisticsQuery(sessionId), cancellationToken);
    }
}
