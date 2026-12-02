using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

public class DisplayingSelectedQuestionState : CommonSessionState
{
    public DisplayingSelectedQuestionState()
    {
    }
    
    public DisplayingSelectedQuestionState(Session session)
    {
        session.GameState.PlayAreaState = SessionPlayAreaState.DisplayingSelectedQuestion;
        session.GameState.Timer = SessionTimer.Create(session.Rules.TimeToAnswerQuestion);
    }

    public override void HandleTick(Session session)
    {
    }
}