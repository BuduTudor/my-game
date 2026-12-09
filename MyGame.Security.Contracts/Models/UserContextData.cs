using MyGame.Security.Contracts.Services;

namespace MyGame.Security.Contracts.Models;

public class UserContextData : IUserContext
{
    public required Guid Id { get; set; }
    public required string Username { get; set; }
}