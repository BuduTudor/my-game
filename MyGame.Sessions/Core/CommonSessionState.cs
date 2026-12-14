using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Core;

public abstract class CommonSessionState : ISessionState
{
    public object? HandleCommand(Session session, object command, IUserContext userContext)
    {
        switch (command)
        {
            case JoinSessionCommand joinCommand:
                return HandleJoin(session, joinCommand, userContext);

            case DisconnectUserCommand disconnectCommand:
                HandleDisconnect(session, disconnectCommand.UserId);
                return null;
            
            case StartSessionCommand:
                HandleStart(session, userContext);
                return null;
            
            case RestartGameCommand:
                HandleRestart(session, userContext);
                return null;

            case PauseSessionCommand:
                HandlePause(session, userContext);
                return null;
            
            case UnpauseSessionCommand:
                HandleUnpause(session, userContext);
                return null;
            
            case AddPlayerCommand:
                HandleAddPlayer(session, userContext);
                return null;
            
            case SelectNextRoundCommand:
                HandleNextRound(session, userContext);
                return null;
            
            case ChangePlayerScoreCommand changePlayerScoreCommand:
                HandleChangePlayerScore(session, changePlayerScoreCommand, userContext);
                return null;

            default:
                HandleStateSpecificCommand(session, command, userContext);
                return null;
        }
    }

    protected virtual void HandleStateSpecificCommand(Session session, object command, IUserContext userContext)
    {
    }

    public abstract void HandleTick(Session session);

    private static JoinSessionResult HandleJoin(Session session, JoinSessionCommand command, IUserContext userContext)
    {
        if (command.User?.Username != userContext.Username) return new JoinSessionResult(false);
        
        if (session.GameState.Showman.Id == userContext.Id)
        {
            var participant = session.GameState.Showman;
            participant.IsDisconnected = false;
            participant.DisplayName = command.User?.NickName ?? userContext.Username;
            participant.Avatar = command.User?.Avatar ?? participant.Avatar;
            session.AddEvent(new UserConnected { UserId = participant.Id, DisplayName = participant.DisplayName });
            return new JoinSessionResult(true, session.GameState);
        }

        var player = session.GameState.Players.FirstOrDefault(x => x.Id == userContext.Id);
        if (player == null)
        {
            if (session.GameState.Players.Count >= session.GameState.MaximumNumberOfPlayers)
                return new JoinSessionResult(false);

            player = new SessionPlayer
            {
                Id = userContext.Id,
                DisplayName = command.User?.NickName ?? userContext.Username,
                Avatar = command.User?.Avatar
            };
            session.GameState.Players.Add(player);
            session.AddEvent(new UserJoined { UserId = player.Id, DisplayName = player.DisplayName });
            return new JoinSessionResult(true, session.GameState, true);
        }

        player.IsDisconnected = false;
        player.DisplayName = command.User?.NickName ?? userContext.Username;
        player.Avatar = command.User?.Avatar ?? player.Avatar;
        session.AddEvent(new UserConnected { UserId = player.Id, DisplayName = player.DisplayName });
        return new JoinSessionResult(true, session.GameState);
    }

    private static void HandleDisconnect(Session session, Guid userId)
    {
        if (session.GameState.Showman.Id == userId)
        {
            var participant = session.GameState.Showman;
            participant.IsDisconnected = true;
            session.AddEvent(new UserDisconnected { UserId = participant.Id, DisplayName = participant.DisplayName });
            return;
        }

        var player = session.GameState.Players.FirstOrDefault(x => x.Id == userId);
        if (player != null)
        {
            player.IsDisconnected = true;
            session.AddEvent(new UserDisconnected { UserId = player.Id, DisplayName = player.DisplayName });
        }
    }
    
    private static void HandleStart(Session session, IUserContext userContext)
    {
        if (!IsShowman(session, userContext)) return;

        session.GameState.RunningState = SessionRunningState.Running;
        session.TransitionToNextRound();
        session.AddEvent(new SessionStarted());
        session.State = new PresentingRoundState(session);
    }

    private static void HandleRestart(Session session, IUserContext userContext)
    {
        if (!IsShowman(session, userContext)) return;

        session.GameState.RunningState = SessionRunningState.NotStarted;
        session.GameState.Action = new SessionAction();
        session.GameState.Timer = SessionTimer.Create(TimeSpan.Zero);
        session.GameState.PlayAreaState = SessionPlayAreaState.Empty;
        session.GameState.CurrentRound = 0;
        session.GameState.CurrentQuestion = null;
        session.GameState.QuestionPrice = null;
        session.GameState.AnsweredQuestions.Clear();
        session.GameState.FinishedThemes.Clear();
        foreach (var player in session.GameState.Players)
        {
            player.IsReady = false;
            player.Score = 0;
            player.ClearQuestionStatus();
        }
        session.State = new SessionNotStartedState();
        session.AddEvent(new SessionRestarted());
    }

    private static void HandlePause(Session session, IUserContext userContext)
    {
        if (!IsParticipant(session, userContext)) return;
        
        session.GameState.RunningState = SessionRunningState.Paused;
        session.GameState.Timer.Pause();
        session.AddEvent(new SessionPaused { PausedBy = userContext.Id });
    }
    
    private static void HandleUnpause(Session session, IUserContext userContext)
    {
        if (!IsParticipant(session, userContext)) return;

        session.GameState.RunningState = SessionRunningState.Running;
        session.GameState.Timer.Unpause();
        session.AddEvent(new SessionUnpaused { UnpausedBy = userContext.Id });
    }

    private static void HandleAddPlayer(Session session, IUserContext userContext)
    {
        if (!IsShowman(session, userContext) || session.GameState.MaximumNumberOfPlayers == 8) return;

        ++session.GameState.MaximumNumberOfPlayers;
        session.AddEvent(new PlayerAdded());
    }
    
    private static void HandleNextRound(Session session, IUserContext userContext)
    {
        if (!IsShowman(session, userContext)) return;

        session.GameState.CurrentRound++;
        session.State = new PresentingRoundState(session);
        session.AddEvent(new PresentingRound { Round = session.GameState.CurrentRound });
    }

    private static void HandleChangePlayerScore(Session session, ChangePlayerScoreCommand changePlayerScoreCommand, IUserContext userContext)
    {
        if (!IsShowman(session, userContext)) return;
        
        var player = session.GameState.Players.FirstOrDefault(x => x.Id == changePlayerScoreCommand.PlayerId);
        if (player == null) return;

        player.Score = changePlayerScoreCommand.Score;
        session.AddEvent(new PlayerScoreChanged { PlayerId = player.Id, Score = player.Score });
    }
    
    protected static bool IsShowman(Session session, IUserContext userContext) => session.GameState.Showman.Id == userContext.Id;
    
    protected static bool IsPlayer(Session session, IUserContext userContext) => session.GameState.Players.Any(x => x.Id == userContext.Id);
    
    protected static bool IsParticipant(Session session, IUserContext userContext) => IsShowman(session, userContext) || IsPlayer(session, userContext);
}
