using Mediator;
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

            case PauseGameCommand:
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
            session.AddEvent(new UserConnected(participant));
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
            session.AddEvent(new UserJoined(player));
            return new JoinSessionResult(true, session.GameState, true);
        }

        player.IsDisconnected = false;
        player.DisplayName = command.User?.NickName ?? userContext.Username;
        player.Avatar = command.User?.Avatar ?? player.Avatar;
        session.AddEvent(new UserConnected(player));
        return new JoinSessionResult(true, session.GameState);
    }

    private static void HandleDisconnect(Session session, Guid userId)
    {
        if (session.GameState.Showman.Id == userId)
        {
            var participant = session.GameState.Showman;
            participant.IsDisconnected = true;
            session.AddEvent(new UserDisconnected(participant));
            return;
        }

        var player = session.GameState.Players.FirstOrDefault(x => x.Id == userId);
        if (player != null)
        {
            player.IsDisconnected = true;
            session.AddEvent(new UserDisconnected(player));
        }
    }
}
