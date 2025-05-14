using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Infrastructure.Exceptions;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Services;
using System.Text.Json;

namespace MyGame.Sessions.CommandHandlers;

public class JoinSessionCommandHandler(
    MyGameContext myGameContext,
    IGameSessionStorage gameSessionStorage,
    IUserContext userContext,
    IGameStateSender stateSender) : ICommandHandler<JoinSessionCommand, bool>
{
    public async ValueTask<bool> Handle(JoinSessionCommand command, CancellationToken cancellationToken)
    {
        var session = gameSessionStorage.Get(command.SessionId);
        if (session == null)
        {
            var gameSession = await myGameContext
                .Sessions
                .Include(x => x.Players)
                .Where(x => x.Id == command.SessionId)
                .FirstOrDefaultAsync(cancellationToken) ?? throw new NotFoundException(command.SessionId);

            session = JsonSerializer.Deserialize<GameSession>(gameSession.State.StateJson)!;
            gameSessionStorage.Add(session);
        }

        GameSessionParticipant? participant = null;
        if (session.Showman.Id == userContext.Id)
        {
            participant = session.Showman;
        }
        else if (session.Players.Any(x => x.Id == userContext.Id))
        {
            participant = session.Players.First(x => x.Id == userContext.Id);
        }
        else if (session.Players.Count < session.MaximumNumberOfPlayers)
        {
            participant = new GameSessionParticipant
            {
                Id = userContext.Id
            };
            session.Players.Add(participant);
        }

        if (participant == null) return false;

        var user = await myGameContext.Users.AsNoTracking().Where(x => x.Id == participant.Id).FirstOrDefaultAsync(cancellationToken);
        if (user == null) return false;

        participant.NickName = user.NickName ?? user.Username;
        participant.Avatar = user.Avatar;
        participant.IsDisconnected = false;

        await stateSender.SendGameStateAsync(session.Id);

        return false;
    }
}
