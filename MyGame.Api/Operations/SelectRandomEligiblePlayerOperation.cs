using MyGame.Api.DataAccess;
using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Operations
{
    public class SelectRandomEligiblePlayerOperation : IGameSessionOperation
    {
        private static readonly Random _random = new Random();

        public SelectRandomEligiblePlayerOperation(Guid? excludedUser = null)
        {
            ExcludedUser = excludedUser;
        }

        public Guid? ExcludedUser { get; }

        public async Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator)
        {
            var possibleSelections = session
                .Players
                .Where(x => !x.IsDisconnected)
                .Where(x => ExcludedUser == null || x.Id != ExcludedUser.Value)
                .ToList();

            if (!possibleSelections.Any()) return;

            var minScore = possibleSelections.Min(x => x.CurrentScore);
            var eligiblePlayers = possibleSelections.Where(x => x.CurrentScore == minScore).ToList();
            var player = eligiblePlayers[_random.Next(eligiblePlayers.Count)];
            await coordinator.ExecuteOperationAsync(session.Id, new SelectPlayerOperation(session.Showman.Id, player.Id));
        }
    }
}
