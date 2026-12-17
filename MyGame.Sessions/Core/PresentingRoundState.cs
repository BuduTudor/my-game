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
        var state = session.GameState;
        state.Action = new SessionAction();
        state.Timer = SessionTimer.Create(TimeSpan.FromSeconds(6));
        state.PlayAreaState = SessionPlayAreaState.PresentingRound;
        session.AddEvent(new PresentingRound { Round = state.CurrentRound });
    }

    public override void HandleTick(Session session)
    {
        var state = session.GameState;
        if (!state.Timer.IsExpired()) return;

        if (state.CurrentRound == 1)
        {
            state.Action = new SessionAction
            {
                Kind = SessionActionKind.SelectPlayer,
                Actor = state.Showman.Id
            };
            state.PlayAreaState = SessionPlayAreaState.DisplayingQuestions;
            session.State = new SelectingPlayerState(session);
            session.AddEvent(new SelectingPlayer());
        }
        else if (state.CurrentRound < session.Package.Rounds.Count)
        {
            SessionPlayer? player = null;
            foreach (var connectedPlayer in state.Players.Where(x => !x.IsDisconnected))
            {
                if (player == null || connectedPlayer.Score < player.Score)
                {
                    player = connectedPlayer;
                }
            }

            state.Action = new SessionAction
            {
                Kind = SessionActionKind.SelectQuestion,
                Actor = player?.Id ?? session.GameState.Showman.Id
            };
            state.PlayAreaState = SessionPlayAreaState.DisplayingQuestions;
            session.State = new SelectingQuestionState(session);
            session.AddEvent(new SelectingQuestion());
        }
        else
        {
            session.State = new RemovingFinalThemeQuestionState(session);
        }
    }
}
