using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGame.Database;
using MyGame.Database.Models;
using MyGame.Security.Contracts;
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
    private readonly MyGameContext _myGameContext;

    public SessionsController(IGameCoordinator gameCoordinator, MyGameContext myGameContext, IMediator mediator)
        : base(mediator)
    {
        _gameCoordinator = gameCoordinator;
        _myGameContext = myGameContext;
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

    [HttpGet("{sessionId}/join")]
    public async Task<IActionResult> CanJoin(Guid sessionId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        var result = await _gameCoordinator.CanJoinAsync(sessionId, userId.Value);
        if (!result)
        {
            return StatusCode(StatusCodes.Status412PreconditionFailed);
        }

        return Ok();
    }

    [HttpPut("{sessionId}/readiness")]
    public async Task<IActionResult> ReadinessCheck(Guid sessionId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new ChangeUserReadinessOperation(userId.Value));
        return Ok();
    }

    [HttpPut("{sessionId}/questions/{questionId}/select")]
    public async Task<IActionResult> SelectQuestion(Guid sessionId, Guid questionId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new SelectQuestionOperation(userId.Value, questionId));
        return Ok();
    }

    [HttpPut("{sessionId}/players/{playerId}/select")]
    public async Task<IActionResult> SelectPlayer(Guid sessionId, Guid playerId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new SelectPlayerOperation(userId.Value, playerId));
        return Ok();
    }

    [HttpPut("{sessionId}/pause")]
    public async Task<IActionResult> PauseGame(Guid sessionId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new PauseGameOperation());
        return Ok();
    }

    [HttpPut("{sessionId}/start")]
    public async Task<IActionResult> StartGame(Guid sessionId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new StartGameOperation(userId.Value));
        return Ok();
    }

    [HttpPut("{sessionId}/restart")]
    public async Task<IActionResult> ResetGame(Guid sessionId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new RestartGameOperation(userId.Value));
        return Ok();
    }

    [HttpPut("{sessionId}/answer")]
    public async Task<IActionResult> PlayerWantsToAnswer(Guid sessionId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new PlayerWantsToAnswerOperation(userId.Value));
        return Ok();
    }

    [HttpPut("{sessionId}/answer/correctness/{value}")]
    public async Task<IActionResult> AnswerCorrectness(Guid sessionId, bool value)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new SubmitAnswerCorrectnessOperation(userId.Value, value));
        return Ok();
    }

    [HttpPut("{sessionId}/bet")]
    public async Task<IActionResult> SubmitPlayerBet(Guid sessionId, GameSessionBetCommand command)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        command.UserId = userId.Value;

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new SubmitBetOperation(command));
        return Ok();
    }

    [HttpPut("{sessionId}/nextRound")]
    public async Task<IActionResult> NextRound(Guid sessionId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new SelectNextRoundOperation(userId.Value));
        return Ok();
    }

    [HttpPut("{sessionId}/themes/{themeId}/remove")]
    public async Task<IActionResult> RemoveTheme(Guid sessionId, Guid themeId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new RemoveThemeOperation(userId.Value, themeId));
        return Ok();
    }

    [HttpPut("{sessionId}/bet/finale")]
    public async Task<IActionResult> SubmitFinaleBet(Guid sessionId, GameSessionFinaleBetCommand command)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        command.UserId = userId.Value;

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new SubmitFinaleBetOperation(command));
        return Ok();
    }

    [HttpPut("{sessionId}/answer/finale")]
    public async Task<IActionResult> SubmitFinaleAnswer(Guid sessionId, GameSessionFinaleAnswerCommand command)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        command.UserId = userId.Value;

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new SubmitFinaleAnswerOperation(command));
        return Ok();
    }

    [HttpPut("{sessionId}/questions/skip")]
    public async Task<IActionResult> SkipQuestion(Guid sessionId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new SkipCurrentQuestionOperation(userId.Value));
        return Ok();
    }

    [HttpPut("{sessionId}/players/score")]
    public async Task<IActionResult> ChangePlayerScore(Guid sessionId, ChangePlayerScoreCommand command)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        command.UserId = userId.Value;

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new ChangePlayerScoreOperation(command));
        return Ok();
    }

    [HttpPut("{sessionId}/players/add")]
    public async Task<IActionResult> AddPlayer(Guid sessionId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new AddPlayerOperation(userId.Value));
        return Ok();
    }

    [HttpDelete("{sessionId}")]
    [Authorize(Policy = Policies.AdministratorPrivileges)]
    public async Task<IActionResult> Delete(Guid sessionId)
    {
        await _gameCoordinator.DeleteSessionAsync(sessionId);
        return Ok();
    }
}
