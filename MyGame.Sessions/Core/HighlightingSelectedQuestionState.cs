using Mediator;
using MyGame.Security.Contracts.Services;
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
    }
}