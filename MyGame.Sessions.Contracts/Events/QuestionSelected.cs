namespace MyGame.Sessions.Contracts.Events;

public class QuestionSelected : Event
{
    public Guid QuestionId { get; set; }
    public Guid? SelectedBy { get; set; }
}