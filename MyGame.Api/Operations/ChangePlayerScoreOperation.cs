using MyGame.Api.Commands;
using MyGame.Api.DataAccess;
using MyGame.Api.Models;
using MyGame.Api.Services;

namespace MyGame.Api.Operations
{
    public class ChangePlayerScoreOperation : IGameSessionOperation
    {
        public ChangePlayerScoreOperation(ChangePlayerScoreCommand command)
        {
            Command = command;
        }

        public ChangePlayerScoreCommand Command { get; }

        public async Task Execute(GameSession session, MyGameContext context, IGameCoordinator coordinator)
        {
            if (session.Showman.Id != Command.UserId) return;

            var player = session.Players.FirstOrDefault(x => x.Id == Command.PlayerId);
            if (player == null) return;

            player.CurrentScore = Command.Score;
            session.RequiresSave = true;

            await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
            {
                state.Players
            });
        }
    }
}
