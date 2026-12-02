using System.Security.Cryptography;
using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

public class SelectingQuestionState : CommonSessionState
{
    public SelectingQuestionState()
    {
    }
    
    public SelectingQuestionState(Session session)
    {
        session.GameState.PlayAreaState = SessionPlayAreaState.SelectingQuestion;
        session.GameState.Timer = SessionTimer.Create(session.Rules.TimeToChooseQuestionByPlayers);
    }

    protected override void HandleStateSpecificCommand(Session session, ICommand command, IUserContext userContext)
    {
        if (command is SelectQuestionCommand selectQuestionCommand)
        {
            if (!session.CanExecuteAction(userContext.Id)) return;
            
            SelectQuestion(session, selectQuestionCommand.QuestionId);
        }
    }

    public override void HandleTick(Session session)
    {
        if (!session.GameState.Timer.IsExpired()) return;

        var allRemainingQuestions = session
            .GameState
            .Round
            .Themes
            .SelectMany(x => x
                .Questions
                .Where(y => !y.Done))
            .ToArray();
        var nextQuestionIndex = RandomNumberGenerator.GetInt32(0, allRemainingQuestions.Length);
        SelectQuestion(session, allRemainingQuestions[nextQuestionIndex].Id);
    }

    private void SelectQuestion(Session session, Guid questionId)
    {
        if (session.GameState.CurrentQuestion != null) return;

        foreach (var theme in session.Package.Rounds[session.GameState.CurrentRound - 1].Themes)
        {
            foreach (var question in theme.Questions.Where(question => question.Id == questionId))
            {
                session.GameState.CurrentQuestion = question;
                break;
            }

            if (session.GameState.CurrentQuestion != null) break;
        }

        if (session.GameState.CurrentQuestion == null)
        {
            // TODO: Decide what to do in this case
            return;
        }
        
        
    }
}