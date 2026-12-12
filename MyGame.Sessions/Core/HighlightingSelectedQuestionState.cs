using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

[SessionState("session:state:highlighting-selected-question:v1")]
public class HighlightingSelectedQuestionState : CommonSessionState
{
    public HighlightingSelectedQuestionState()
    {
    }
    
    public HighlightingSelectedQuestionState(Session session)
    {
        session.GameState.Timer = SessionTimer.Create(TimeSpan.FromSeconds(2));
    }

    public override void HandleTick(Session session)
    {
        if (!session.GameState.Timer.IsExpired()) return;

        session.State = new DisplayingSelectedQuestionState(session);
        session.AddEvent(new DisplayingSelectedQuestion { QuestionId = session.GameState.CurrentQuestion ?? Guid.Empty });        
    }
}
