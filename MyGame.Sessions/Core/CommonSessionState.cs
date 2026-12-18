using System.Text.Json;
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

            case RemovePlayerCommand removePlayerCommand:
                HandleRemovePlayer(session, removePlayerCommand.PlayerId);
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
      
        var state = session.GameState;
        if (state.RunningState == SessionRunningState.Finished) return new JoinSessionResult(false);

        if (state.Showman.Id == userContext.Id)
        {
            var participant = state.Showman;
            participant.IsDisconnected = false;
            participant.DisplayName = command.User?.NickName ?? userContext.Username;
            participant.Avatar = command.User?.Avatar ?? participant.Avatar;
            session.AddEvent(new UserConnected { UserId = participant.Id, DisplayName = participant.DisplayName });
            return new JoinSessionResult(true, CloneGameState(state));
        }

        var player = state.Players.FirstOrDefault(x => x.Id == userContext.Id);
        if (player == null)
        {
            if (state.Players.Count >= state.MaximumNumberOfPlayers)
                return new JoinSessionResult(false);

            player = new SessionPlayer
            {
                Id = userContext.Id,
                DisplayName = command.User?.NickName ?? userContext.Username,
                Avatar = command.User?.Avatar
            };
            state.Players.Add(player);
            session.AddEvent(new UserJoined { UserId = player.Id, DisplayName = player.DisplayName });
            return new JoinSessionResult(true, CloneGameState(state), true);
        }

        player.IsDisconnected = false;
        player.DisplayName = command.User?.NickName ?? userContext.Username;
        player.Avatar = command.User?.Avatar ?? player.Avatar;
        session.AddEvent(new UserConnected { UserId = player.Id, DisplayName = player.DisplayName });
        return new JoinSessionResult(true, CloneGameState(state));
    }

    private static SessionGameState CloneGameState(SessionGameState state)
    {
        var serialized = JsonSerializer.Serialize(state);
        return JsonSerializer.Deserialize<SessionGameState>(serialized)!;
    }

    private static void HandleDisconnect(Session session, Guid userId)
    {
        var state = session.GameState;
        if (state.Showman.Id == userId)
        {
            var participant = state.Showman;
            participant.IsDisconnected = true;
            session.AddEvent(new UserDisconnected { UserId = participant.Id, DisplayName = participant.DisplayName });
            return;
        }

        var player = state.Players.FirstOrDefault(x => x.Id == userId);
        if (player == null) return;
        
        player.IsDisconnected = true;
        session.AddEvent(new UserDisconnected { UserId = player.Id, DisplayName = player.DisplayName });
    }

    private static void HandleRemovePlayer(Session session, Guid playerId)
    {
        var player = session.GameState.Players.FirstOrDefault(x => x.Id == playerId);
        if (player == null) return;

        session.GameState.Players.Remove(player);
        session.AddEvent(new UserDisconnected { UserId = playerId, DisplayName = player.DisplayName });
    }
    
    private static void HandleStart(Session session, IUserContext userContext)
    {
        if (!IsShowman(session, userContext)) return;
        if (session.GameState.RunningState != SessionRunningState.NotStarted) return;

        session.GameState.RunningState = SessionRunningState.Running;
        session.TransitionToNextRound();
        session.AddEvent(new SessionStarted());
        session.State = new PresentingRoundState(session);
    }

    private static void HandleRestart(Session session, IUserContext userContext)
    {
        if (!IsShowman(session, userContext)) return;

        var state = session.GameState;
        state.RunningState = SessionRunningState.NotStarted;
        state.Action = new SessionAction();
        state.Timer = SessionTimer.Create(TimeSpan.Zero);
        state.PlayAreaState = SessionPlayAreaState.Empty;
        state.CurrentRound = 0;
        state.CurrentQuestion = null;
        state.QuestionPrice = null;
        state.AnsweredQuestions.Clear();
        state.FinishedThemes.Clear();
        foreach (var player in state.Players)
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
        
        var state = session.GameState;
        state.RunningState = SessionRunningState.Paused;
        state.Timer.Pause();
        session.AddEvent(new SessionPaused { PausedBy = userContext.Id });
    }
    
    private static void HandleUnpause(Session session, IUserContext userContext)
    {
        if (!IsParticipant(session, userContext)) return;

        var state = session.GameState;
        state.RunningState = SessionRunningState.Running;
        state.Timer.Unpause();
        session.AddEvent(new SessionUnpaused { UnpausedBy = userContext.Id });
    }

    private static void HandleAddPlayer(Session session, IUserContext userContext)
    {
        var state = session.GameState;
        if (!IsShowman(session, userContext) || state.MaximumNumberOfPlayers == 8) return;

        ++state.MaximumNumberOfPlayers;
        session.AddEvent(new PlayerAdded());
    }
    
    private static void HandleNextRound(Session session, IUserContext userContext)
    {
        if (!IsShowman(session, userContext)) return;
        
        session.TransitionToNextRound();

        session.State = new PresentingRoundState(session);
    }

    private static void HandleChangePlayerScore(Session session, ChangePlayerScoreCommand changePlayerScoreCommand, IUserContext userContext)
    {
        var state = session.GameState;
        if (!IsShowman(session, userContext)) return;
        
        var player = state.Players.FirstOrDefault(x => x.Id == changePlayerScoreCommand.PlayerId);
        if (player == null) return;

        player.Score = changePlayerScoreCommand.Score;
        session.AddEvent(new PlayerScoreChanged { PlayerId = player.Id, Score = player.Score });
    }
    
    protected static bool IsShowman(Session session, IUserContext userContext) => session.GameState.Showman.Id == userContext.Id;
    
    protected static bool IsPlayer(Session session, IUserContext userContext) => session.GameState.Players.Any(x => x.Id == userContext.Id);
    
    protected static bool IsParticipant(Session session, IUserContext userContext) => IsShowman(session, userContext) || IsPlayer(session, userContext);
}
