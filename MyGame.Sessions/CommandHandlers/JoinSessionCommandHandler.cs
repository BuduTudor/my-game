using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Services;
using System.Text.Json;
using MyGame.Packages.Contracts.Queries;
using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Core;

namespace MyGame.Sessions.CommandHandlers;

public class JoinSessionCommandHandler(
    MyGameContext myGameContext,
    IGameSessionStorage gameSessionStorage,
    IUserContext userContext,
    IMediator mediator) : ICommandHandler<JoinSessionCommand, bool>
{
    public async ValueTask<bool> Handle(JoinSessionCommand command, CancellationToken cancellationToken)
    {
        var session = await LoadSessionAsync(command.SessionId, cancellationToken);
        if (session == null) return false;
        
        var user = await myGameContext
            .Users
            .Where(x => x.Id == userContext.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (user == null) return false;

        SessionParticipant? participant = null;
        if (session.GameState.Showman.Id == user.Id)
        {
            participant = session.GameState.Showman;
        }
        else if (session.GameState.Players.Any(x => x.Id == user.Id))
        {
            participant = session.GameState.Players.First(x => x.Id == user.Id);
        }
        else if (session.GameState.Players.Count < session.GameState.MaximumNumberOfPlayers)
        {
            participant = new SessionParticipant();
            var sessionEntity = await myGameContext
                .Sessions
                .FirstAsync(x => x.Id == command.SessionId, cancellationToken);
            sessionEntity.Players.Add(user);
            await myGameContext.SaveChangesAsync(cancellationToken);
        }

        if (participant == null) return false;
        
        participant.IsDisconnected = false;
        participant.DisplayName = user.DisplayName;
        session.AddEvent(new UserConnected(participant.Id));

        return true;
    }
    
    private async Task<Session?> LoadSessionAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(sessionId);
        if (session != null) return session;
        
        var sessionEntity = await myGameContext
            .Sessions
            .Where(x => x.Id == sessionId)
            .Include(x => x.GameState)
            .FirstOrDefaultAsync(cancellationToken);
        if (sessionEntity == null) return null;
        
        var stateType = typeof(SessionNotStartedState)
            .Assembly
            .GetTypes()
            .Where(x => typeof(ISessionState).IsAssignableFrom(x))
            .FirstOrDefault(x => x.Name == sessionEntity.GameState.Name);
        if (stateType == null) return null;
        
        var package = await mediator.Send(new GetPackageQuery(sessionEntity.PackageId), cancellationToken);
        if (package == null) return null;

        var gameState = JsonSerializer.Deserialize<SessionGameState>(sessionEntity.GameState.Json);
        if (gameState == null) return null;
        
        var showman = await myGameContext
            .Users
            .Where(x => x.Id == sessionEntity.ShowmanId)
            .FirstOrDefaultAsync(cancellationToken);
        if (showman == null) return null;

        session = new Session(gameState, package, new GameSessionRules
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

        gameSessionStorage.Add(session);
        
        return session;
    }
}
