using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

[SessionState("session:state:displaying-final-results:v1")]
public class DisplayingFinalResultsState : CommonSessionState
{
    public DisplayingFinalResultsState()
    {
    }

    public DisplayingFinalResultsState(Session session)
    {
        var state = session.GameState;
        state.RunningState = SessionRunningState.Finished;
        state.CurrentQuestion = null;
        state.Action = new SessionAction();
        state.PlayAreaState = SessionPlayAreaState.DisplayingFinalResults;
        state.Timer = SessionTimer.Create(TimeSpan.Zero);
        session.AddEvent(new SessionEnded());
    }

    public override void HandleTick(Session session)
    {
    }
}
