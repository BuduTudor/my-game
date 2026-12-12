using System.Security.Cryptography;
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
            if (session.GameState.Action.Kind != SessionActionKind.SelectQuestion ||
                session.GameState.Action.Actor != userContext.Id) return;
            
            SelectQuestion(session, selectQuestionCommand.QuestionId, userContext.Id);
        }
    }

    public override void HandleTick(Session session)
    {
        if (!session.GameState.Timer.IsExpired()) return;

        if (session.RemainingQuestions.Count == 0) return;

        var nextQuestionIndex = RandomNumberGenerator.GetInt32(0, session.RemainingQuestions.Count);
        SelectQuestion(session, session.RemainingQuestions.ElementAt(nextQuestionIndex));
    }

    private static void SelectQuestion(Session session, Guid questionId, Guid? selectedBy = null)
    {
        if (session.GameState.CurrentQuestion != null) return;
        if (!session.RemainingQuestions.Contains(questionId)) return;

        // The picker owns the question for its lifetime; if no one answers it
        // correctly, they pick the next question.
        var picker = session.GameState.Action.Actor;
        session.GameState.CurrentQuestion = questionId;
        session.GameState.Action = new SessionAction { Target = picker };
        session.AddEvent(new QuestionSelected { QuestionId = questionId, SelectedBy = selectedBy });

        session.State = new HighlightingSelectedQuestionState(session);
    }
}
