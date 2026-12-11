using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

[SessionState("session:state:displaying-selected-question:v1")]
public class DisplayingSelectedQuestionState : CommonSessionState
{
    public DisplayingSelectedQuestionState()
    {
    }
    
    public DisplayingSelectedQuestionState(Session session)
    {
        session.GameState.PlayAreaState = SessionPlayAreaState.DisplayingSelectedQuestion;
        session.GameState.ActionState = SessionActionState.WaitingForPlayerToChooseToAnswer;
        session.GameState.Timer = SessionTimer.Create(TimeSpan.FromSeconds(session.Rules.TimeToAnswerQuestion));
    }

    public override void HandleTick(Session session)
    {
    }
}