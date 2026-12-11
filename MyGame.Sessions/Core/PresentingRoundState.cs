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
        session.GameState.Timer = SessionTimer.Create(TimeSpan.FromSeconds(8));
        session.GameState.PlayAreaState = SessionPlayAreaState.PresentingRound;
        session.AddEvent(new PresentingRound { Round = session.GameState.CurrentRound });
    }

    public override void HandleTick(Session session)
    {
        if (!session.GameState.Timer.IsExpired()) return;
        
        if (session.GameState.NextActionExecutedBy == null)
        {
            session.GameState.NextActionExecutedBy = session.GameState.Showman.Id;
            session.GameState.CurrentActionSelectablePlayers = session.GameState.Players.Where(x => !x.IsDisconnected)
                .Select(x => x.Id).ToHashSet();
            session.GameState.PlayAreaState = SessionPlayAreaState.DisplayingQuestions;
            session.State = new SelectingPlayerState(session);
            session.AddEvent(new SelectingPlayer());
        }
        else
        {
            session.State = new SelectingQuestionState(session);
            session.AddEvent(new SelectingQuestion());
        }
    }
}