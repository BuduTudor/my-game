using Mediator;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

public class SessionNotStartedState : CommonSessionState
{
    protected override void HandleStateSpecificCommand(Session session, ICommand command, IUserContext userContext)
    {
        if (command is StartGameCommand)
        {
            if (session.GameState.Showman.Id != userContext.Id ||
                session.GameState.Players.Count == 0) return;
            
            StartSession(session);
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
        session.AddEvent(new GameSessionStarted());
        session.State = new PresentingRoundState(session);
    }
}