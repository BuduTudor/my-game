using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class SubmitPlayerAnswerRequestCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender,
    IUserContext userContext) : ICommandHandler<SubmitPlayerAnswerRequestCommand>
{
    private static readonly SemaphoreSlim Semaphore = new(1, 1);
    
    public async ValueTask<Unit> Handle(SubmitPlayerAnswerRequestCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session?.CurrentQuestion == null ||
            session.PausedAt != null ||
            session.UserAnsweringQuestion != null ||
            session.UserMakingABet != null ||
            session.IsFinalRound ||
            session.Showman.Id == userContext.Id ||
            session.Players.All(x => x.Id != userContext.Id) ||
            session.WrongAnswers.Contains(userContext.Id)) return Unit.Value;

        try
        {
            await Semaphore.WaitAsync(cancellationToken);
            if (session.UserAnsweringQuestion == null)
            {
                session.UserAnsweringQuestion = userContext.Id;
                session.RequiresSave = true;
            }
        }
        finally
        {
            Semaphore.Release();
        }

        if (session.UserAnsweringQuestion != userContext.Id) return Unit.Value;
        
        session.Timer?.Pause();
        session.PreviousTimer = session.Timer;
        session.Timer = new GameSessionTimer(session.Rules.TimeToAnswerQuestion);
        session.RequiresSave = true;

        await gameStateSender.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.UserAnsweringQuestion,
            state.Timer
        });
        return Unit.Value;
    }
}