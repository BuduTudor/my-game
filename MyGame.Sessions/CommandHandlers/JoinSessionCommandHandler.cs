using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Security.Contracts.Models;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Core;
using MyGame.Sessions.Services;
using System.Text.Json;
using MyGame.Database.Entities;
using MyGame.Packages.Contracts.Queries;

namespace MyGame.Sessions.CommandHandlers;

public class JoinSessionCommandHandler(
    IDbContextFactory<MyGameContext> contextFactory,
    IGameSessionStorage gameSessionStorage,
    IUserContext userContext,
    IMediator mediator) : ICommandHandler<JoinSessionCommand, JoinSessionResult>
{
    private static readonly TimeSpan JoinTimeout = TimeSpan.FromSeconds(5);

    public async ValueTask<JoinSessionResult> Handle(JoinSessionCommand command, CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var session = await LoadSessionAsync(context, command.SessionId, cancellationToken);
        if (session == null) return new JoinSessionResult(false);
        
        var user = await FindUserAsync(context, userContext.Id, cancellationToken);
        if (user == null) return new JoinSessionResult(false);

        var response = new TaskCompletionSource<object?>(TaskCreationOptions.RunContinuationsAsynchronously);
        command.User = new UserInfo
        {
            Username = user.Username,
            NickName = user.NickName,
            Avatar = user.Avatar
        };
        await session.Commands.Writer.WriteAsync(new SessionCommandEnvelope(command, CreateUserSnapshot(), response), cancellationToken);

        JoinSessionResult result;
        try
        {
            result = (JoinSessionResult)(await response.Task.WaitAsync(JoinTimeout, cancellationToken))!;
            result.Package = session.Package;
        }
        catch (OperationCanceledException)
        {
            return new JoinSessionResult(false);
        }

        if (result is { Successful: true, NewPlayer: true })
        {
            context.Entry(user).State = EntityState.Unchanged;
            var sessionEntity = await context
                .Sessions
                .FirstAsync(x => x.Id == command.SessionId, cancellationToken);
            sessionEntity.Players.Add(user);
            await context.SaveChangesAsync(cancellationToken);
        }

        return result;
    }

    private async Task<Session?> LoadSessionAsync(MyGameContext context, Guid sessionId, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(sessionId);
        if (session != null) return session;
        
        var sessionEntity = await context
            .Sessions
            .AsNoTracking()
            .Where(x => x.Id == sessionId)
            .Include(x => x.GameState)
            .FirstOrDefaultAsync(cancellationToken);
        if (sessionEntity == null) return null;
        
        var stateType = sessionEntity.GameState.Name.GetStateType();
        if (stateType == null) return null;
        
        var package = await mediator.Send(new GetPackageQuery(sessionEntity.PackageId), cancellationToken);
        if (package == null) return null;

        var gameState = JsonSerializer.Deserialize<SessionGameState>(sessionEntity.GameState.Json);
        if (gameState == null) return null;
        
        var showman = await context
            .Users
            .AsNoTracking()
            .Where(x => x.Id == sessionEntity.ShowmanId)
            .FirstOrDefaultAsync(cancellationToken);
        if (showman == null) return null;

        session = new Session(sessionId, gameState, package, new GameSessionRules
        {
            NoPenaltyForWrongAnswer = showman.NoPenaltyForWrongAnswer,
            TimeToAnswerQuestion = showman.TimeToAnswerQuestion,
            TimeToChooseQuestionByPlayers = showman.TimeToChooseQuestionByPlayers,
            TimeToGiveSecretQuestionAway = showman.TimeToGiveSecretQuestionAway,
            TimeToMakeABet = showman.TimeToMakeABet,
            TimeToSelectFinalTheme = showman.TimeToSelectFinalTheme,
            TimeToThinkOnFinalQuestion = showman.TimeToThinkOnFinalQuestion
        })
        {
            State = (ISessionState)Activator.CreateInstance(stateType)!
        };

        var roundIndex = session.GameState.CurrentRound - 1;
        if (roundIndex >= 0 && roundIndex < session.Package.Rounds.Count)
        {
            session.RemainingQuestions = session
                .Package
                .Rounds[session.GameState.CurrentRound - 1]
                .Themes
                .SelectMany(x => x.Questions.Select(y => y.Id))
                .Except(session.GameState.AnsweredQuestions)
                .ToHashSet();
        }

        return gameSessionStorage.Add(session);
    }

    private UserContextData CreateUserSnapshot()
    {
        return new UserContextData
        {
            Id = userContext.Id,
            Username = userContext.Username
        };
    }

    private static async Task<UserEntity?> FindUserAsync(MyGameContext context, Guid userId, CancellationToken cancellationToken) => await context
        .Users
        .AsNoTracking()
        .FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);
}
