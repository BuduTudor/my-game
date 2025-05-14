using System.Security.Cryptography;
using Mediator;
using MyGame.Security.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Actions;

internal class SelectNextQuestionLogicAction : IGameLogicAction
{
    public bool CanBePerformed(GameSession session)
    {
        return session is { UserSelectingQuestion: not null, DisplayingCorrectAnswer: false };
    }

    public ValueTask<Unit> ExecuteAsync(IMediator mediator, GameSession session, CancellationToken cancellationToken = default)
    {
        var questions = session.Rounds[session.CurrentRound - 1].Themes.SelectMany(x => x.Questions).Where(x => !x.IsComplete).ToArray();
        var question = questions[RandomNumberGenerator.GetInt32(0, questions.Length)];
        using (new UserImpersonator(session.GetImpersonatedUser(session.UserSelectingQuestion!.Value)))
        {
            return mediator.Send(new SelectQuestionCommand(session.Id, question.Id), cancellationToken);
        }
    }
}
