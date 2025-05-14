using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Security.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.GameLogicCommands;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class SkipCurrentQuestionCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IUserContext userContext,
    IMediator mediator) : ICommandHandler<SkipCurrentQuestionCommand>
{
    public async ValueTask<Unit> Handle(SkipCurrentQuestionCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session == null ||
            session.PausedAt != null ||
            session.CurrentQuestion == null ||
            session.Showman.Id != userContext.Id) return Unit.Value;
        
        if (session.UserAnsweringQuestion == null && session is { DisplayingCorrectAnswer: true, IsFinalRound: false })
        {
            await mediator.Send(new TransitionToNextQuestionCommand(session.Id), cancellationToken);
            return Unit.Value;
        }
        session.UserAnsweringQuestion = null;

        using (new UserImpersonator(session.GetImpersonatedUser(session.Showman.Id)))
        {
            await mediator.Send(new SubmitAnswerCorrectnessCommand(session.Id, false), cancellationToken);
        }
        return Unit.Value;
    }
}