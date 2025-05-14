using System.Security.Cryptography;
using Mediator;
using MyGame.Security.Services;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Actions;

internal class RemoveRandomFinaleThemeLogicAction : IGameLogicAction
{
    public bool CanBePerformed(GameSession session)
    {
        return session is { IsFinalRound: true, UserRemovingTheme: not null };
    }

    public ValueTask<Unit> ExecuteAsync(IMediator mediator, GameSession session, CancellationToken cancellationToken = default)
    {
        using (new UserImpersonator(session.GetImpersonatedUser(session.UserRemovingTheme ?? session.Showman.Id)))
        {
            var themes = session.Rounds[session.CurrentRound - 1].Themes.Where(x => !x.IsRemoved).ToArray();
            var theme = themes[RandomNumberGenerator.GetInt32(0, themes.Length)];
            return mediator.Send(new RemoveFinaleThemeCommand(session.Id, theme.Id), cancellationToken);
        }
    }
}
