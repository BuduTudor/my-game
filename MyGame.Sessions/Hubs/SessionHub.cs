using System.Collections.Concurrent;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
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
    private static readonly ConcurrentDictionary<string, Guid> SessionIdLookup = new();

    public async Task<JoinSessionResult> JoinSession(Guid sessionId)
    {
        var command = new JoinSessionCommand(sessionId);
        var result = await mediator.Send(command);

        if (!result.Successful) return result;
        
        logger.LogInformation("User {UserId} connected to session {SessionId}", userContext.Id, sessionId);
        
        await Groups.AddToGroupAsync(Context.ConnectionId, sessionId.ToString());

        SessionIdLookup.AddOrUpdate(Context.ConnectionId, sessionId, (_, _) => sessionId);
        return result;
    }

    public async Task PauseSession(Guid sessionId)
    {
        await mediator.Send(new AddSessionCommand(sessionId, new PauseSessionCommand(sessionId)));
    }

    public async Task UnpauseSession(Guid sessionId)
    {
        await mediator.Send(new AddSessionCommand(sessionId, new UnpauseSessionCommand(sessionId)));
    }
    
    public async Task StartSession(Guid sessionId)
    {
        await mediator.Send(new AddSessionCommand(sessionId, new StartSessionCommand(sessionId)));
    }

    public async Task RestartSession(Guid sessionId)
    {
        await mediator.Send(new AddSessionCommand(sessionId, new RestartGameCommand(sessionId)));
    }

    public async Task SelectPlayer(Guid sessionId, Guid playerId)
    {
        await mediator.Send(new AddSessionCommand(sessionId, new SelectPlayerCommand(sessionId, playerId)));
    }

    public async Task ChangeReadiness(Guid sessionId)
    {
        await mediator.Send(new AddSessionCommand(sessionId, new ChangePlayerReadinessCommand(sessionId)));
    }

    public async Task AddPlayer(Guid sessionId)
    {
        await mediator.Send(new AddSessionCommand(sessionId, new AddPlayerCommand(sessionId)));
    }

    public async Task SelectQuestion(Guid sessionId, Guid questionId)
    {
        await mediator.Send(new AddSessionCommand(sessionId, new SelectQuestionCommand(sessionId, questionId)));
    }
    
    public async Task SendIntentionToAnswer(Guid sessionId)
    {
        await mediator.Send(new AddSessionCommand(sessionId, new SendIntentionToAnswerCommand(sessionId)));
    }

    public async Task SubmitAnswerCorrectness(Guid sessionId, bool isCorrect, double multiplier)
    {
        await mediator.Send(new AddSessionCommand(sessionId, new SubmitAnswerCorrectnessCommand(sessionId, isCorrect, multiplier)));
    }

    public async Task SubmitAnswer(Guid sessionId, int? option, string? text)
    {
        await mediator.Send(new AddSessionCommand(sessionId, new SubmitAnswerCommand(sessionId, option, text)));
    }

    public async Task SubmitBet(Guid sessionId, int amount, bool isPass, bool isFullSend)
    {
        await mediator.Send(new AddSessionCommand(sessionId, new SubmitBetCommand
        {
            SessionId = sessionId,
            Amount = amount,
            IsPass = isPass,
            IsFullSend = isFullSend
        }));
    }

    public async Task SkipQuestion(Guid sessionId)
    {
        await mediator.Send(new AddSessionCommand(sessionId, new SkipCurrentQuestionCommand(sessionId)));
    }

    public async Task PassQuestion(Guid sessionId)
    {
        await mediator.Send(new AddSessionCommand(sessionId, new PassQuestionCommand(sessionId)));
    }

    public async Task SubmitQuestionPrice(Guid sessionId, int price)
    {
        await mediator.Send(new AddSessionCommand(sessionId, new SubmitQuestionPriceCommand(sessionId, price)));
    }

    public async Task SelectNextRound(Guid sessionId)
    {
        await mediator.Send(new AddSessionCommand(sessionId, new SelectNextRoundCommand(sessionId)));
    }

    public async Task ChangePlayerScore(Guid sessionId, Guid playerId, int score)
    {
        await mediator.Send(new AddSessionCommand(sessionId, new ChangePlayerScoreCommand(sessionId, playerId, score)));
    }

    public async Task RemoveFinaleTheme(Guid sessionId, Guid themeId)
    {
        await mediator.Send(new AddSessionCommand(sessionId, new RemoveFinaleThemeCommand(sessionId, themeId)));
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (SessionIdLookup.TryGetValue(Context.ConnectionId, out var sessionId))
        {
            await mediator.Send(new AddSessionCommand(sessionId, new DisconnectUserCommand(sessionId, userContext.Id)));
            SessionIdLookup.Remove(Context.ConnectionId, out _);
        }

        await base.OnDisconnectedAsync(exception);
    }
}
