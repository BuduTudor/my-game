using Microsoft.EntityFrameworkCore;
using MyGame.Infrastructure.Responses;

namespace MyGame.Infrastructure.Extensions;

public static class QueryableExtensions
{
    public static async Task<PaginatedResult<T>> PaginateAsync<T>(this IQueryable<T> source, int pageSize, int page, CancellationToken cancellationToken = default)
    {
        var totalItemsCount = await source.CountAsync(cancellationToken).ConfigureAwait(false);

        var lastPossiblePage = (totalItemsCount / pageSize) + 1;
        var currentPage = Math.Min(Math.Max(1, page), lastPossiblePage);

        var items = await source.Skip((currentPage - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

        return new PaginatedResult<T>
        {
            Items = items,
            TotalItemsCount = totalItemsCount
        };
    }
}
