using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

[SessionState("session:state:displaying-no-question-message:v1")]
public class DisplayingNoQuestionMessageState : CommonSessionState
{
    public DisplayingNoQuestionMessageState()
    {
        
    }

    public DisplayingNoQuestionMessageState(Session session)
    {
        var state = session.GameState;
        state.PlayAreaState = SessionPlayAreaState.DisplayingNoQuestionMessage;
        state.Action.Kind = SessionActionKind.None;
        state.Timer = SessionTimer.Create(TimeSpan.FromSeconds(4));
    }
    
    public override void HandleTick(Session session)
    {
        var state = session.GameState;
        if (!state.Timer.IsExpired()) return;

        state.AnsweredQuestions.Add(state.CurrentQuestion!.Value);
        session.RemainingQuestions.Remove(state.CurrentQuestion!.Value);
        session.MarkThemeCompletion();
        
        if (session.RemainingQuestions.Count != 0)
        {
            state.Action.Kind = SessionActionKind.SelectQuestion;
            state.CurrentQuestion = null;
            session.State = new SelectingQuestionState(session);
            session.AddEvent(new SelectingQuestion());
            return;
        }
        
        if (state.CurrentRound >= session.Package.Rounds.Count)
        {
            session.State = new DisplayingFinalResultsState(session);
            session.AddEvent(new DisplayingFinalResults());
            return;
        }

        session.TransitionToNextRound();
        session.State = new PresentingRoundState(session);
        session.AddEvent(new PresentingRound());
    }
}