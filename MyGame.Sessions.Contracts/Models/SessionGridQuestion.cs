namespace MyGame.Sessions.Contracts.Models;

public class SessionGridQuestion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int Price { get; set; }
    public bool Done { get; set; }
}