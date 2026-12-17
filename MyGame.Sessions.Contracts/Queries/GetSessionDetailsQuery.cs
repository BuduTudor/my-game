using Mediator;
using MyGame.Sessions.Contracts.Responses;

namespace MyGame.Sessions.Contracts.Queries;

public class GetSessionDetailsQuery(Guid sessionId) : IQuery<SessionDetails?>
{
    public Guid SessionId { get; } = sessionId;
}