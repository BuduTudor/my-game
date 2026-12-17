using Mediator;
using MyGame.Sessions.Contracts.Responses;

namespace MyGame.Sessions.Contracts.Queries;

public class GetActiveSessionsListQuery : IQuery<SessionListItem[]>;