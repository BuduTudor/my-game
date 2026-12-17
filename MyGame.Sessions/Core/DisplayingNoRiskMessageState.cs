using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

[SessionState("session:state:displaying-no-risk-message:v1")]
public class DisplayingNoRiskMessageState : CommonSessionState
{
    public DisplayingNoRiskMessageState()
    {
        
    }

    public DisplayingNoRiskMessageState(Session session)
    {
        var state = session.GameState;
        state.PlayAreaState = SessionPlayAreaState.DisplayingNoRiskMessage;
        state.Timer = SessionTimer.Create(TimeSpan.FromSeconds(4));
    }
    
    public override void HandleTick(Session session)
    {
        var state = session.GameState;
        if (!state.Timer.IsExpired()) return;

        state.Action.Kind = SessionActionKind.Answer;
        state.Action.Target = state.Action.Actor;
        session.State = new DisplayingSelectedQuestionState(session);
        session.AddEvent(new DisplayingSelectedQuestion { QuestionId = state.CurrentQuestion ?? Guid.Empty });
    }
}