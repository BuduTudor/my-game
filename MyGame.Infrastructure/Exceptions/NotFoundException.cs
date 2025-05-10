namespace MyGame.Infrastructure.Exceptions;

public class NotFoundException(object entityId) : Exception("Entity not found")
{
    public object EntityId { get; } = entityId;
}
