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
        session.GameState.PlayAreaState = SessionPlayAreaState.DisplayingNoRiskMessage;
        session.GameState.Timer = SessionTimer.Create(TimeSpan.FromSeconds(4));
    }
    
    public override void HandleTick(Session session)
    {
        if (!session.GameState.Timer.IsExpired()) return;

        session.GameState.Action.Kind = SessionActionKind.Answer;
        session.GameState.Action.Target = session.GameState.Action.Actor;
        session.State = new DisplayingSelectedQuestionState(session);
        session.AddEvent(new DisplayingSelectedQuestion { QuestionId = session.GameState.CurrentQuestion ?? Guid.Empty });
    }
}