using Mediator;
using MyGame.Sessions.Contracts.Responses;

namespace MyGame.Sessions.Contracts.Queries;

public class GetSessionStatisticsQuery(Guid sessionId) : IQuery<SessionStatistics?>
{
    public Guid SessionId { get; } = sessionId;
}
