using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

public class HighlightingSelectedQuestionState : CommonSessionState
{
    public HighlightingSelectedQuestionState()
    {
    }
    
    public HighlightingSelectedQuestionState(Session session)
    {
        session.GameState.Timer = SessionTimer.Create(2);
    }

    public override void HandleTick(Session session)
    {
    }
}