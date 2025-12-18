using Mediator;
using Microsoft.AspNetCore.Mvc;
using MyGame.Infrastructure.Extensions;
using MyGame.Infrastructure.Queries;

namespace MyGame.Api.Controllers;

public abstract class ApiControllerBase(IMediator mediator) : ControllerBase
{
    protected IMediator Mediator { get; } = mediator;

    protected async Task<ActionResult<ICollection<TResult>>> PaginateAsync<TEntity, TResult>(IQueryable<TEntity> source, Func<TEntity, TResult> mapper, int pageSize, int page, CancellationToken cancellationToken = default)
    {
        var result = await source.PaginateAsync(pageSize, page, cancellationToken);

        Response.Headers.Append("Access-Control-Expose-Headers", "X-Pagination");
        Response.Headers.Append("X-Pagination", result.TotalItemsCount.ToString());

        return result.Items.Select(x => mapper(x)).ToList();
    }

    protected async Task<ActionResult<ICollection<TResult>>> PaginateAsync<TResult>(PaginatedQuery<TResult> query, CancellationToken cancellationToken = default)
    {
        var result = await Mediator.Send(query, cancellationToken);

        Response.Headers.Append("Access-Control-Expose-Headers", "X-Pagination");
        Response.Headers.Append("X-Pagination", result.TotalItemsCount.ToString());

        return Ok(result.Items);
    }
}
