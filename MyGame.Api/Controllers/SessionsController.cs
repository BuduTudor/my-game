using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGame.Security.Contracts.Models;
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

    [HttpPut("{sessionId:guid}/join")]
    public async Task<IActionResult> Join([FromRoute] Guid sessionId, CancellationToken cancellationToken = default)
    {
        var joined = await Mediator.Send(new JoinSessionCommand(sessionId), cancellationToken);
        return !joined ? StatusCode(StatusCodes.Status412PreconditionFailed) : NoContent();
    }

    [HttpPut("{sessionId:guid}/readiness")]
    public async Task<IActionResult> ReadinessCheck([FromRoute] Guid sessionId, CancellationToken cancellationToken = default)
    {
        await Mediator.Send(new ChangeUserReadinessCommand(sessionId), cancellationToken);
        
        return NoContent();
    }

    [HttpPut("{sessionId:guid}/questions/{questionId:guid}/select")]
    public async Task<IActionResult> SelectQuestion([FromRoute] Guid sessionId, [FromRoute] Guid questionId, CancellationToken cancellationToken = default)
    {
        await Mediator.Send(new SelectQuestionCommand(sessionId, questionId), cancellationToken);
        
        return NoContent();
    }

    [HttpPut("{sessionId:guid}/players/{playerId:guid}/select")]
    public async Task<IActionResult> SelectPlayer([FromRoute] Guid sessionId, [FromRoute] Guid playerId, CancellationToken cancellationToken = default)
    {
        await Mediator.Send(new SelectPlayerCommand(sessionId, playerId), cancellationToken);
        
        return NoContent();
    }

    [HttpPut("{sessionId:guid}/pause")]
    public async Task<IActionResult> PauseGame([FromRoute] Guid sessionId, CancellationToken cancellationToken = default)
    {
        await Mediator.Send(new PauseGameCommand(sessionId), cancellationToken);
        
        return NoContent();
    }

    [HttpPut("{sessionId:guid}/start")]
    public async Task<IActionResult> StartGame([FromRoute] Guid sessionId, CancellationToken cancellationToken = default)
    {
        await Mediator.Send(new StartGameCommand(sessionId), cancellationToken);
        
        return NoContent();
    }

    [HttpPut("{sessionId:guid}/restart")]
    public async Task<IActionResult> ResetGame([FromRoute] Guid sessionId, CancellationToken cancellationToken = default)
    {
        await Mediator.Send(new RestartGameCommand(sessionId), cancellationToken);
        
        return NoContent();
    }

    [HttpPut("{sessionId:guid}/answer")]
    public async Task<IActionResult> PlayerWantsToAnswer([FromRoute] Guid sessionId, CancellationToken cancellationToken = default)
    {
        await Mediator.Send(new SubmitPlayerAnswerRequestCommand(sessionId), cancellationToken);
        
        return NoContent();
    }

    [HttpPut("{sessionId:guid}/answer/correctness/{value:bool}")]
    public async Task<IActionResult> AnswerCorrectness([FromRoute] Guid sessionId, [FromRoute] bool value, CancellationToken cancellationToken = default)
    {
        await Mediator.Send(new SubmitAnswerCorrectnessCommand(sessionId, value), cancellationToken);
        
        return NoContent();
    }

    [HttpPut("{sessionId:guid}/bet")]
    public async Task<IActionResult> SubmitPlayerBet([FromRoute] Guid sessionId, [FromBody] SubmitBetCommand command, CancellationToken cancellationToken = default)
    {
        command.SessionId = sessionId;
        await Mediator.Send(command, cancellationToken);
        
        return NoContent();
    }

    [HttpPut("{sessionId:guid}/nextRound")]
    public async Task<IActionResult> NextRound([FromRoute] Guid sessionId, CancellationToken cancellationToken = default)
    {
        await Mediator.Send(new SelectNextRoundCommand(sessionId), cancellationToken);
        
        return NoContent();
    }

    [HttpPut("{sessionId:guid}/themes/{themeId:guid}/remove")]
    public async Task<IActionResult> RemoveTheme([FromRoute] Guid sessionId, [FromRoute] Guid themeId, CancellationToken cancellationToken = default)
    {
        await Mediator.Send(new RemoveFinaleThemeCommand(sessionId, themeId), cancellationToken);
        
        return NoContent();
    }

    [HttpPut("{sessionId:guid}/bet/finale")]
    public async Task<IActionResult> SubmitFinaleBet([FromRoute] Guid sessionId, [FromBody] SubmitFinaleBetCommand command, CancellationToken cancellationToken = default)
    {
        command.SessionId = sessionId;
        await Mediator.Send(command, cancellationToken);

        return NoContent();
    }

    [HttpPut("{sessionId:guid}/answer/finale")]
    public async Task<IActionResult> SubmitFinaleAnswer([FromRoute] Guid sessionId, [FromBody] SubmitFinaleAnswerCommand command, CancellationToken cancellationToken = default)
    {
        command.SessionId = sessionId;
        await Mediator.Send(command, cancellationToken);

        return NoContent();
    }

    [HttpPut("{sessionId:guid}/questions/skip")]
    public async Task<IActionResult> SkipQuestion([FromRoute] Guid sessionId, CancellationToken cancellationToken = default)
    {
        await Mediator.Send(new SkipCurrentQuestionCommand(sessionId), cancellationToken);
        
        return NoContent();
    }

    [HttpPut("{sessionId:guid}/players/score")]
    public async Task<IActionResult> ChangePlayerScore([FromRoute] Guid sessionId, [FromBody] ChangePlayerScoreCommand command, CancellationToken cancellationToken = default)
    {
        command.SessionId = sessionId;
        await Mediator.Send(command, cancellationToken);

        return NoContent();
    }

    [HttpPut("{sessionId:guid}/players/add")]
    public async Task<IActionResult> AddPlayer([FromRoute] Guid sessionId, CancellationToken cancellationToken = default)
    {
        await Mediator.Send(new AddPlayerCommand(sessionId), cancellationToken);
        
        return NoContent();
    }

    [HttpDelete("{sessionId:guid}")]
    [Authorize(Policy = Policies.AdministratorPrivileges)]
    public async Task<IActionResult> Delete([FromRoute] Guid sessionId, CancellationToken cancellationToken = default)
    {
        await Mediator.Send(new DeleteSessionCommand(sessionId), cancellationToken);

        return NoContent();
    }
}
