namespace MyGame.Infrastructure.Responses;

public class NotFoundExceptionResponseMessage : ExceptionResponseMessage
{
    public required object EntityId { get; set; }
}
