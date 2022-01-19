using Microsoft.EntityFrameworkCore;
using MyGame.Api.DataAccess;
using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Operations
{
    public class JoinSessionOperation : IGameSessionOperation
    {
        public JoinSessionOperation(Guid userId)
        {
            UserId = userId;
        }

        public Guid UserId { get; }

        public async Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator)
        {
            GameSessionParticipant? participant = null;

            if (session.Showman.Id == UserId)
            {
                participant = session.Showman;
            }
            else if (session.Players.Any(x => x.Id == UserId))
            {
                participant = session.Players.First(x => x.Id == UserId);
            }
            else if (session.Players.Count < session.MaximumNumberOfPlayers)
            {
                participant = new GameSessionParticipant
                {
                    Id = UserId,
                    CurrentScore = 0,
                    IsDisconnected = false
                };
                session.Players.Add(participant);
            }

            if (participant == null) return;

            session.RequiresSave = true;

            var user = await context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == participant.Id);
            if (user == null) return;

            participant.NickName = user.NickName ?? user.Username;
            participant.Avatar = user.Avatar;
            participant.IsDisconnected = false;

            await coordinator.SendGameStateAsync(session.Id);
            await coordinator.SendPlayerAvatarsAsync(session.Id);
        }
    }
}
