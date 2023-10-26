using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyGame.Api.Commands;
using MyGame.Api.DataAccess;
using MyGame.Api.Extensions;
using MyGame.Api.Operations;
using MyGame.Api.Services;

namespace MyGame.Api.Controllers;

[Route("api/sessions")]
[ApiController]
[Authorize]
public class SessionsController : ControllerBase
{
    private readonly IGameCoordinator _gameCoordinator;
    private readonly MyGameContext _myGameContext;

    public SessionsController(IGameCoordinator gameCoordinator, MyGameContext myGameContext)
    {
        _gameCoordinator = gameCoordinator;
        _myGameContext = myGameContext;
    }

    [HttpPost]
    public async Task<IActionResult> CreateSession([FromBody] CreateGameSessionCommand command)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        command.ShowmanId = userId.Value;

        var sessionId = await _gameCoordinator.CreateGameAsync(command).ConfigureAwait(false);

        return Ok(sessionId);
    }

    [HttpGet]
    public async Task<IActionResult> GetSessions(CancellationToken cancellationToken, [FromQuery] int pageSize = 10, [FromQuery] int page = 1)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        var baseQuery = _myGameContext
            .Sessions
            .AsNoTracking()
            .Include(x => x.Players)
            .Include(x => x.Showman)
            .OrderByDescending(x => x.CreatedOn);
        var totalItemsCount = await baseQuery.CountAsync(cancellationToken).ConfigureAwait(false);

        var lastPossiblePage = (totalItemsCount / pageSize) + 1;
        var currentPage = Math.Min(Math.Max(1, page), lastPossiblePage);

        var items = await baseQuery.Skip((currentPage - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken).ConfigureAwait(false);

        Response.Headers.Add("Access-Control-Expose-Headers", "X-Pagination");
        Response.Headers.Add("X-Pagination", totalItemsCount.ToString());

        return Ok(items.Select(x => x.ToSessionListInfo(userId.Value)));
    }

    [HttpGet("{sessionId}/join")]
    public async Task<IActionResult> CanJoin(Guid sessionId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        var result = await _gameCoordinator.CanJoinAsync(sessionId, userId.Value).ConfigureAwait(false);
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

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new ChangeUserReadinessOperation(userId.Value)).ConfigureAwait(false);
        return Ok();
    }

    [HttpPut("{sessionId}/questions/{questionId}/select")]
    public async Task<IActionResult> SelectQuestion(Guid sessionId, Guid questionId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new SelectQuestionOperation(userId.Value, questionId)).ConfigureAwait(false);
        return Ok();
    }

    [HttpPut("{sessionId}/players/{playerId}/select")]
    public async Task<IActionResult> SelectPlayer(Guid sessionId, Guid playerId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new SelectPlayerOperation(userId.Value, playerId)).ConfigureAwait(false);
        return Ok();
    }

    [HttpPut("{sessionId}/pause")]
    public async Task<IActionResult> PauseGame(Guid sessionId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new PauseGameOperation()).ConfigureAwait(false);
        return Ok();
    }

    [HttpPut("{sessionId}/start")]
    public async Task<IActionResult> StartGame(Guid sessionId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new StartGameOperation(userId.Value)).ConfigureAwait(false);
        return Ok();
    }

    [HttpPut("{sessionId}/restart")]
    public async Task<IActionResult> ResetGame(Guid sessionId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new RestartGameOperation(userId.Value)).ConfigureAwait(false);
        return Ok();
    }

    [HttpPut("{sessionId}/answer")]
    public async Task<IActionResult> PlayerWantsToAnswer(Guid sessionId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new PlayerWantsToAnswerOperation(userId.Value)).ConfigureAwait(false);
        return Ok();
    }

    [HttpPut("{sessionId}/answer/correctness/{value}")]
    public async Task<IActionResult> AnswerCorrectness(Guid sessionId, bool value)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new SubmitAnswerCorrectnessOperation(userId.Value, value)).ConfigureAwait(false);
        return Ok();
    }

    [HttpPut("{sessionId}/bet")]
    public async Task<IActionResult> SubmitPlayerBet(Guid sessionId, GameSessionBetCommand command)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        command.UserId = userId.Value;

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new SubmitBetOperation(command)).ConfigureAwait(false);
        return Ok();
    }

    [HttpPut("{sessionId}/nextRound")]
    public async Task<IActionResult> NextRound(Guid sessionId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new SelectNextRoundOperation(userId.Value)).ConfigureAwait(false);
        return Ok();
    }

    [HttpPut("{sessionId}/themes/{themeId}/remove")]
    public async Task<IActionResult> RemoveTheme(Guid sessionId, Guid themeId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new RemoveThemeOperation(userId.Value, themeId)).ConfigureAwait(false);
        return Ok();
    }

    [HttpPut("{sessionId}/bet/finale")]
    public async Task<IActionResult> SubmitFinaleBet(Guid sessionId, GameSessionFinaleBetCommand command)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        command.UserId = userId.Value;

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new SubmitFinaleBetOperation(command)).ConfigureAwait(false);
        return Ok();
    }

    [HttpPut("{sessionId}/answer/finale")]
    public async Task<IActionResult> SubmitFinaleAnswer(Guid sessionId, GameSessionFinaleAnswerCommand command)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        command.UserId = userId.Value;

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new SubmitFinaleAnswerOperation(command)).ConfigureAwait(false);
        return Ok();
    }

    [HttpPut("{sessionId}/questions/skip")]
    public async Task<IActionResult> SkipQuestion(Guid sessionId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new SkipCurrentQuestionOperation(userId.Value)).ConfigureAwait(false);
        return Ok();
    }

    [HttpPut("{sessionId}/players/score")]
    public async Task<IActionResult> ChangePlayerScore(Guid sessionId, ChangePlayerScoreCommand command)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        command.UserId = userId.Value;

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new ChangePlayerScoreOperation(command)).ConfigureAwait(false);
        return Ok();
    }

    [HttpPut("{sessionId}/players/add")]
    public async Task<IActionResult> AddPlayer(Guid sessionId)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        await _gameCoordinator.ExecuteOperationAsync(sessionId, new AddPlayerOperation(userId.Value)).ConfigureAwait(false);
        return Ok();
    }

    [HttpDelete("{sessionId}")]
    public async Task<IActionResult> Delete(Guid sessionId)
    {
        await _gameCoordinator.DeleteSessionAsync(sessionId).ConfigureAwait(false);
        return Ok();
    }
}
