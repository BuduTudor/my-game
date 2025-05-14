using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class SkipCurrentQuestionCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender,
    IUserContext userContext) : ICommandHandler<SkipCurrentQuestionCommand>
{
    public async ValueTask<Unit> Handle(SkipCurrentQuestionCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session == null ||
            session.PausedAt != null ||
            session.CurrentQuestion == null ||
            session.Showman.Id != userContext.Id) return Unit.Value;
        
        if (session.UserAnsweringQuestion == null && session.DisplayingCorrectAnswer && !session.IsFinalRound)
        {
            // await new NextQuestionTransitionAction().ExecuteAsync(session, coordinator);
            return Unit.Value;
        }
        session.UserAnsweringQuestion = null;
        
        // await coordinator.ExecuteOperationAsync(session.Id, new SubmitAnswerCorrectnessOperation(UserId, false));
        return Unit.Value;
    }
}