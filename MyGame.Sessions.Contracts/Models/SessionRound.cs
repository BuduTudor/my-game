namespace MyGame.Sessions.Contracts.Models;

public class SessionRound
{
    public string Name { get; set; } = string.Empty;
    public List<SessionTheme> Themes { get; set; } = [];
}