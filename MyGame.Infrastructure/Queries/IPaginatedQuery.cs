using Mediator;
using MyGame.Infrastructure.Responses;

namespace MyGame.Infrastructure.Queries;

public abstract class PaginatedQuery<TResult>(int page, int pageSize) : IQuery<PaginatedResult<TResult>>
{
    public int Page { get; } = page;
    public int PageSize { get; } = pageSize;
}
