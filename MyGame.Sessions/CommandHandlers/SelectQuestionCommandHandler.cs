using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Extensions;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.CommandHandlers;

public class SelectQuestionCommandHandler(
    IGameSessionStorage gameSessionStorage,
    IGameStateSender gameStateSender,
    ISessionMessageChannel sessionMessageChannel,
    IUserContext userContext) : ICommandHandler<SelectQuestionCommand>
{
    public async ValueTask<Unit> Handle(SelectQuestionCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session is not { IsStarted: true } ||
            session.PausedAt != null ||
            session.CurrentQuestion != null ||
            session.UserSelectingQuestion != userContext.Id)
            return Unit.Value;
        
        var (theme, question) = session.FindQuestion(command.QuestionId);
        if (question == null || theme == null || question.IsComplete) return Unit.Value;

        session.CurrentQuestion = question.ToCurrentQuestion(theme, userContext.Id);
        session.UserSelectingQuestion = null;
        session.LastQuestionSelectedBy = userContext.Id;
        session.WrongAnswers.Clear();
        session.Timer = new GameSessionTimer(2);
        session.DisplayingSelectedQuestion = true;

        await sessionMessageChannel.Add(new(session.Id, "QuestionSelected", command.QuestionId), cancellationToken);
        
        return Unit.Value;
    }
}