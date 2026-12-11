using System.Security.Cryptography;
using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

[SessionState("session:state:selecting-question:v1")]
public class SelectingQuestionState : CommonSessionState
{
    public SelectingQuestionState()
    {
    }
    
    public SelectingQuestionState(Session session)
    {
        session.GameState.PlayAreaState = SessionPlayAreaState.DisplayingQuestions;
        session.GameState.Timer = SessionTimer.Create(TimeSpan.FromSeconds(session.Rules.TimeToChooseQuestionByPlayers));
    }

    protected override void HandleStateSpecificCommand(Session session, object command, IUserContext userContext)
    {
        if (command is SelectQuestionCommand selectQuestionCommand)
        {
            if (!session.CanExecuteAction(userContext.Id)) return;
            
            SelectQuestion(session, selectQuestionCommand.QuestionId, userContext.Id);
        }
    }

    public override void HandleTick(Session session)
    {
        if (!session.GameState.Timer.IsExpired()) return;

        var nextQuestionIndex = RandomNumberGenerator.GetInt32(0, session.RemainingQuestions.Count);
        SelectQuestion(session, session.RemainingQuestions.ElementAt(nextQuestionIndex));
    }

    private void SelectQuestion(Session session, Guid questionId, Guid? selectedBy = null)
    {
        if (session.GameState.CurrentQuestion != null) return;
        
        session.GameState.CurrentQuestion = questionId;
        session.AddEvent(new QuestionSelected { QuestionId = questionId, SelectedBy = selectedBy });

        session.State = new HighlightingSelectedQuestionState(session);
    }
}