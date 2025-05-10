using Mediator;

namespace MyGame.Sessions.Contracts.Commands;

public class SubmitFinaleAnswerCommand : ICommand
{
    public Guid SessionId { get; set; }
    public string Answer { get; set; } = string.Empty;
}
