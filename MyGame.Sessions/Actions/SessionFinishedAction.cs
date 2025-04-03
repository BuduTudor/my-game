using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Services;

namespace MyGame.Sessions.Actions;

internal class SessionFinishedAction : IGameAction
{
    public bool CanBePerformed(GameSession session)
    {
        return session.IsFinalRound &&
            session.DisplayingCorrectAnswer;
    }

    public async Task ExecuteAsync(GameSession session, IGameCoordinator coordinator)
    {
        session.DisplayingCorrectAnswer = false;
        session.FinishedOn = DateTime.UtcNow;
        session.Timer = null;
        session.RequiresSave = true;
        session.CurrentQuestion = null;

        await coordinator.SendPartialUpdateAsync(session.Id, (state) => new
        {
            state.DisplayingCorrectAnswer,
            state.Timer,
            state.IsFinished,
            state.CurrentQuestion
        });
    }
}
