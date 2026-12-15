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
        session.GameState.RunningState = SessionRunningState.Finished;
        session.GameState.CurrentQuestion = null;
        session.GameState.Action = new SessionAction();
        session.GameState.PlayAreaState = SessionPlayAreaState.DisplayingFinalResults;
        session.GameState.Timer = SessionTimer.Create(TimeSpan.Zero);
        session.AddEvent(new SessionEnded());
    }

    public override void HandleTick(Session session)
    {
    }
}
