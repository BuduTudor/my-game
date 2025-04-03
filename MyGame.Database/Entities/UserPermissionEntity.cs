namespace MyGame.Database.Entities;

public class UserPermissionEntity
{
    public Guid Id { get; set; }
    public required string Value { get; set; }
    public Guid UserId { get; set; }
    public UserEntity User { get; set; } = null!;
}
