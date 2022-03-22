using MyGame.Api.DataAccess;
using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Operations
{
    public class AddPlayerOperation : IGameSessionOperation
    {
        public AddPlayerOperation(Guid userId)
        {
            UserId = userId;
        }

        public Guid UserId { get; }

        public async Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator)
        {
            if (UserId != session.Showman.Id) return;

            if (session.MaximumNumberOfPlayers >= 8) return;

            ++session.MaximumNumberOfPlayers;
            session.RequiresSave = true;

            await coordinator.SendPartialUpdateAsync(session.Id, state => new
            {
                state.MaximumNumberOfPlayers
            });
        }
    }
}
