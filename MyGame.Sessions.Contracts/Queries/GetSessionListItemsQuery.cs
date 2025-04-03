using MyGame.Infrastructure.Queries;
using MyGame.Sessions.Contracts.Responses;

namespace MyGame.Sessions.Contracts.Queries;

public class GetSessionListItemsQuery(int page, int pageSize) : PaginatedQuery<SessionListItem>(page, pageSize)
{
}
