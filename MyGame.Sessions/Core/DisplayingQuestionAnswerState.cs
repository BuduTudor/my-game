using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

[SessionState("session:state:displaying-question-answer:v1")]
public class DisplayingQuestionAnswerState : CommonSessionState
{
    public DisplayingQuestionAnswerState()
    {
        
    }

    public DisplayingQuestionAnswerState(Session session)
    {
        session.GameState.PlayAreaState = SessionPlayAreaState.DisplayingAnswer;
    }
    
    public override void HandleTick(Session session)
    {
        if (!session.GameState.Timer.IsExpired())
            return;
        
        var state = session.GameState;
        state.CurrentQuestion = null;

        if (session.RemainingQuestions.Count > 0)
        {
            state.Action = new SessionAction
            {
                Kind = SessionActionKind.SelectQuestion,
                Actor = state.Action.Target ?? state.Players.FirstOrDefault(x => x.IsDisconnected == false)?.Id
            };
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