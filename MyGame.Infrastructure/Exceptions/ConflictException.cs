namespace MyGame.Infrastructure.Exceptions;

public class ConflictException(object id, string name) : Exception("Such an object already exists")
{
    public object Id { get; } = id;
    public string Name { get; } = name;
}
