namespace MyGame.Sessions.Contracts.Commands;

public class SubmitQuestionPriceCommand(Guid sessionId, int price)
{
    public Guid SessionId { get; } = sessionId;
    public int Price { get; } = price;
}
