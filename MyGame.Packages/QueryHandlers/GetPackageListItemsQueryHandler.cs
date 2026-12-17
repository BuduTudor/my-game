using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Packages.Contracts.Queries;
using MyGame.Packages.Contracts.Responses;

namespace MyGame.Packages.QueryHandlers;

public class GetPackageListItemsQueryHandler(IDbContextFactory<MyGameContext> contextFactory) : IQueryHandler<GetPackageListItemsQuery, PackageListItem[]>
{
    public async ValueTask<PackageListItem[]> Handle(GetPackageListItemsQuery query, CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await context
            .Packages
            .AsNoTracking()
            .OrderByDescending(x => x.UploadedAt)
            .Select(x => new PackageListItem
            {
                Id = x.Id,
                Name = x.Name
            })
            .ToArrayAsync(cancellationToken);
    }
}
