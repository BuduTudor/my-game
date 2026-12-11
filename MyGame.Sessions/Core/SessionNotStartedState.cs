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
        if (command is StartSessionCommand)
        {
            if (session.GameState.Showman.Id != userContext.Id ||
                session.GameState.Players.Count == 0) return;
            
            StartSession(session);
        }
        else if (command is ChangePlayerReadinessCommand)
        {
            var player = session.GameState.Players.FirstOrDefault(x => x.Id == userContext.Id);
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

    public override void HandleTick(Session session)
    {
        if (session.GameState.Players.Count > 0 &&
            session.GameState.Players.Count(x => x.IsReady) == session.GameState.MaximumNumberOfPlayers &&
            session.GameState.RunningState == SessionRunningState.NotStarted)
        {
            StartSession(session);
        }
    }

    private static void StartSession(Session session)
    {
        session.GameState.RunningState = SessionRunningState.Running;
        session.TransitionToNextRound();
        session.AddEvent(new GameSessionStarted());
        session.State = new PresentingRoundState(session);
    }
}