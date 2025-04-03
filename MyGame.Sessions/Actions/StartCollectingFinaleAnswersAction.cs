using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Operations;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.Actions;

internal class StartCollectingFinaleAnswersAction : IGameAction
{
    public bool CanBePerformed(GameSession session)
    {
        return session.IsFinalRound &&
            session.BettingOnFinalRound;
    }

    public async Task ExecuteAsync(GameSession session, IGameCoordinator coordinator)
    {
        var players = session.Players.Where(x => x.CurrentScore > 0 && !x.IsDisconnected && x.FinalRoundBet == null).ToList();
        foreach (var player in players)
        {
            player.FinalRoundBet = player.CurrentScore;
        }
        await coordinator
            .ExecuteOperationAsync(session.Id, new StartCollectingFinaleAnswersOperation());
    }
}
