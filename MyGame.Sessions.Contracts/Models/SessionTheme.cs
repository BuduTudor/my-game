namespace MyGame.Sessions.Contracts.Models;

public class SessionTheme
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public bool IsRemoved { get; set; }
    public List<SessionGridQuestion> Questions { get; set; } = [];
}