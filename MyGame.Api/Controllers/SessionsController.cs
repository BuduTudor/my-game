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
    public async Task<ActionResult<ICollection<SessionListItem>>> GetSessions([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        return await PaginateAsync(new GetSessionListItemsQuery(page, pageSize), cancellationToken);
    }
}
