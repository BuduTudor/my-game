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
        if (session.RemainingQuestions.Count == 1)
        {
            SelectQuestion(session, session.RemainingQuestions.First());
        }
    }

    protected override void HandleStateSpecificCommand(Session session, object command, IUserContext userContext)
    {
        if (command is not SelectQuestionCommand selectQuestionCommand) return;
        
        var state = session.GameState;
        if (state.Action.Kind != SessionActionKind.SelectQuestion ||
            state.Action.Actor != userContext.Id) return;
            
        SelectQuestion(session, selectQuestionCommand.QuestionId, userContext.Id);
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
        var state = session.GameState;
        if (state.CurrentQuestion != null ||
            !session.RemainingQuestions.Contains(questionId)) return;

        var question = session.Questions[questionId];
        state.CurrentQuestion = questionId;
        state.QuestionPrice = session.Questions[questionId].DisplayPrice;
        if (question.PriceNumberSet is { } set && set.Minimum == set.Maximum && set.Minimum > 0)
        {
            state.QuestionPrice = set.Minimum;
        }
        session.State = new HighlightingSelectedQuestionState(session);
        session.AddEvent(new QuestionSelected { QuestionId = questionId, SelectedBy = selectedBy });
    }
}
