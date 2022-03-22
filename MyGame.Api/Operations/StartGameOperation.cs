using MyGame.Api.DataAccess;
using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Operations
{
    public class StartGameOperation : IGameSessionOperation
    {
        public StartGameOperation(Guid userId)
        {
            UserId = userId;
        }

        public Guid UserId { get; }

        public async Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator)
        {
            if (session.Showman.Id != UserId && session.Players.All(x => x.Id != UserId)) return;

            if (session.Showman.Id != UserId && session.Players.Count < session.MaximumNumberOfPlayers) return;

            if (session.Showman.Id == UserId && !session.Players.Any()) return;

            session.IsStarted = true;
            session.PresentingRound = true;
            session.Timer = new GameSessionTimer(8);
            session.RequiresSave = true;

            await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.IsStarted,
                state.PresentingRound,
                state.Timer
            });
        }
    }
}
