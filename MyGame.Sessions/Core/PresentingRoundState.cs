using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

[SessionState("session:state:presenting-round:v1")]
public class PresentingRoundState : CommonSessionState
{
    public PresentingRoundState()
    {
    }
    
    public PresentingRoundState(Session session)
    {
        session.GameState.Action = new SessionAction();
        session.GameState.Timer = SessionTimer.Create(TimeSpan.FromSeconds(6));
        session.GameState.PlayAreaState = SessionPlayAreaState.PresentingRound;
        session.AddEvent(new PresentingRound { Round = session.GameState.CurrentRound });
    }

    public override void HandleTick(Session session)
    {
        if (!session.GameState.Timer.IsExpired()) return;
        
        session.GameState.Action = new SessionAction
        {
            Kind = SessionActionKind.SelectPlayer,
            Actor = session.GameState.Showman.Id
        };
        session.GameState.PlayAreaState = SessionPlayAreaState.DisplayingQuestions;
        session.State = new SelectingPlayerState(session);
        session.AddEvent(new SelectingPlayer());
    }
}
