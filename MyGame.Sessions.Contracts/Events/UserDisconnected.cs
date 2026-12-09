using MyGame.Sessions.Contracts.Models;

namespace MyGame.Sessions.Contracts.Events;

public class UserDisconnected(SessionParticipant participant) : Event
{
    public Guid UserId { get; } = participant.Id;
    public string DisplayName { get; } = participant.DisplayName;
}
