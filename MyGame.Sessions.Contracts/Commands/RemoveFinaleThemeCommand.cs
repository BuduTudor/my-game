using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class RemoveFinaleThemeCommand(Guid sessionId, Guid themeId) : ICommand
{
    public Guid SessionId { get; } = sessionId;
    public Guid ThemeId { get; } = themeId;
}