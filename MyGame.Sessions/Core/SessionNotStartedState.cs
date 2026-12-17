using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

[SessionState("session:state:session-not-started:v1")]
public class SessionNotStartedState : CommonSessionState
{
    protected override void HandleStateSpecificCommand(Session session, object command, IUserContext userContext)
    {
        switch (command)
        {
            case StartSessionCommand:
            {
                HandleStart(session, userContext);
                break;
            }
            case ChangePlayerReadinessCommand:
            {
                HandlePlayerReadiness(session, userContext);
                break;
            }
        }
    }

    public override void HandleTick(Session session)
    {
        if (session.GameState.Players.Count > 0 &&
            session.GameState.Players.Count(x => x.IsReady) == session.GameState.MaximumNumberOfPlayers &&
            session.GameState.RunningState == SessionRunningState.NotStarted)
        {
            StartSession(session);
        }
    }

    private static void HandleStart(Session session, IUserContext userContext)
    {
        var state = session.GameState;
        if (state.Showman.Id != userContext.Id ||
            state.Players.Count == 0) return;
        
        StartSession(session);
    }
    
    private static void StartSession(Session session)
    {
        var state = session.GameState;
        state.RunningState = SessionRunningState.Running;
        session.TransitionToNextRound();
        session.AddEvent(new SessionStarted());
        session.State = new PresentingRoundState(session);
    }

    private static void HandlePlayerReadiness(Session session, IUserContext userContext)
    {
        var state = session.GameState;
        var player = state.Players.FirstOrDefault(x => x.Id == userContext.Id);
        if (player == null) return;

        if (player.IsReady)
        {
            player.IsReady = false;
            session.AddEvent(new PlayerReady { PlayerId = player.Id });
        }
        else
        {
            player.IsReady = true;
            session.AddEvent(new PlayerNotReady { PlayerId = player.Id });
        }
    }
}