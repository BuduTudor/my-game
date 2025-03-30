using Mediator;
using MyGame.Infrastructure.Responses;

namespace MyGame.Infrastructure.Queries;

public interface IPaginatedQuery<TResult> : IQuery<PaginatedResult<TResult>>
{
    int Page { get; }
    int PageSize { get; }
}
