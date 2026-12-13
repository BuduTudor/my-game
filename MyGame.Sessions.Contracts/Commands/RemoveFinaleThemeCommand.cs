namespace MyGame.Sessions.Contracts.Commands;

public class RemoveFinaleThemeCommand(Guid sessionId, Guid themeId)
{
    public Guid SessionId { get; } = sessionId;
    public Guid ThemeId { get; } = themeId;
}