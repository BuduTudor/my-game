using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGame.Database.Models;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Queries;
using MyGame.Sessions.Contracts.Responses;
using MyGame.Sessions.Operations;
using MyGame.Sessions.Services;

namespace MyGame.Api.Controllers;

[Route("api/sessions")]
[ApiController]
[Authorize]
public class SessionsController : ApiControllerBase
{
    private readonly IGameCoordinator _gameCoordinator;
    private readonly IUserContext _userContext;

    public SessionsController(IGameCoordinator gameCoordinator, IMediator mediator, IUserContext userContext)
        : base(mediator)
    {
        _gameCoordinator = gameCoordinator;
        _userContext = userContext;
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> CreateSession([FromBody] CreateGameSessionCommand command, CancellationToken cancellationToken)
    {
        return await Mediator.Send(command, cancellationToken);
    }

    [HttpGet]
    public async Task<ActionResult<ICollection<SessionListItem>>> GetSessions([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        return await PaginateAsync(new GetSessionListItemsQuery(page, pageSize), cancellationToken);
    }

    [HttpPut("{sessionId}/join")]
    public async Task<IActionResult> Join([FromRoute] Guid sessionId, CancellationToken cancellationToken = default)
    {
        var joined = await Mediator.Send(new JoinSessionCommand(sessionId), cancellationToken);
        if (!joined)
            return StatusCode(StatusCodes.Status412PreconditionFailed);

        return NoContent();
    }

    [HttpPut("{sessionId}/readiness")]
    public async Task<IActionResult> ReadinessCheck(Guid sessionId)
    {
        await _gameCoordinator.ExecuteOperationAsync(sessionId, new ChangeUserReadinessOperation(_userContext.Id));
        return Ok();
    }

    [HttpPut("{sessionId}/questions/{questionId}/select")]
    public async Task<IActionResult> SelectQuestion(Guid sessionId, Guid questionId)
    {
        await _gameCoordinator.ExecuteOperationAsync(sessionId, new SelectQuestionOperation(_userContext.Id, questionId));
        return Ok();
    }

    [HttpPut("{sessionId}/players/{playerId}/select")]
    public async Task<IActionResult> SelectPlayer(Guid sessionId, Guid playerId)
    {
        await _gameCoordinator.ExecuteOperationAsync(sessionId, new SelectPlayerOperation(_userContext.Id, playerId));
        return Ok();
    }

    [HttpPut("{sessionId}/pause")]
    public async Task<IActionResult> PauseGame(Guid sessionId)
    {
        await _gameCoordinator.ExecuteOperationAsync(sessionId, new PauseGameOperation());
        return Ok();
    }

    [HttpPut("{sessionId}/start")]
    public async Task<IActionResult> StartGame(Guid sessionId)
    {
        await _gameCoordinator.ExecuteOperationAsync(sessionId, new StartGameOperation(_userContext.Id));
        return Ok();
    }

    [HttpPut("{sessionId}/restart")]
    public async Task<IActionResult> ResetGame(Guid sessionId)
    {
        await _gameCoordinator.ExecuteOperationAsync(sessionId, new RestartGameOperation(_userContext.Id));
        return Ok();
    }

    [HttpPut("{sessionId}/answer")]
    public async Task<IActionResult> PlayerWantsToAnswer(Guid sessionId)
    {
        await _gameCoordinator.ExecuteOperationAsync(sessionId, new PlayerWantsToAnswerOperation(_userContext.Id));
        return Ok();
    }

    [HttpPut("{sessionId}/answer/correctness/{value}")]
    public async Task<IActionResult> AnswerCorrectness(Guid sessionId, bool value)
    {
        await _gameCoordinator.ExecuteOperationAsync(sessionId, new SubmitAnswerCorrectnessOperation(_userContext.Id, value));
        return Ok();
    }

    [HttpPut("{sessionId}/bet")]
    public async Task<IActionResult> SubmitPlayerBet(Guid sessionId, SubmitBetCommand command, CancellationToken cancellationToken)
    {
        command.SessionId = sessionId;
        await Mediator.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpPut("{sessionId}/nextRound")]
    public async Task<IActionResult> NextRound(Guid sessionId)
    {
        await _gameCoordinator.ExecuteOperationAsync(sessionId, new SelectNextRoundOperation(_userContext.Id));
        return Ok();
    }

    [HttpPut("{sessionId}/themes/{themeId}/remove")]
    public async Task<IActionResult> RemoveTheme(Guid sessionId, Guid themeId)
    {
        await _gameCoordinator.ExecuteOperationAsync(sessionId, new RemoveThemeOperation(_userContext.Id, themeId));
        return Ok();
    }

    [HttpPut("{sessionId}/bet/finale")]
    public async Task<IActionResult> SubmitFinaleBet(Guid sessionId, SubmitFinaleBetCommand command, CancellationToken cancellationToken)
    {
        command.SessionId = sessionId;
        await Mediator.Send(command, cancellationToken);

        return NoContent();
    }

    [HttpPut("{sessionId}/answer/finale")]
    public async Task<IActionResult> SubmitFinaleAnswer(Guid sessionId, SubmitFinaleAnswerCommand command, CancellationToken cancellationToken)
    {
        command.SessionId = sessionId;
        await Mediator.Send(command, cancellationToken);

        return NoContent();
    }

    [HttpPut("{sessionId}/questions/skip")]
    public async Task<IActionResult> SkipQuestion(Guid sessionId)
    {
        await _gameCoordinator.ExecuteOperationAsync(sessionId, new SkipCurrentQuestionOperation(_userContext.Id));
        return Ok();
    }

    [HttpPut("{sessionId}/players/score")]
    public async Task<IActionResult> ChangePlayerScore(Guid sessionId, ChangePlayerScoreCommand command, CancellationToken cancellationToken)
    {
        command.SessionId = sessionId;
        await Mediator.Send(command, cancellationToken);

        return NoContent();
    }

    [HttpPut("{sessionId}/players/add")]
    public async Task<IActionResult> AddPlayer(Guid sessionId)
    {
        await _gameCoordinator.ExecuteOperationAsync(sessionId, new AddPlayerOperation(_userContext.Id));
        return Ok();
    }

    [HttpDelete("{sessionId}")]
    [Authorize(Policy = Policies.AdministratorPrivileges)]
    public async Task<IActionResult> Delete(Guid sessionId, CancellationToken cancellationToken = default)
    {
        await Mediator.Send(new DeleteSessionCommand(sessionId), cancellationToken);

        return NoContent();
    }
}
