using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Infrastructure.Extensions;
using MyGame.Infrastructure.Responses;
using MyGame.Packages.Contracts.Models;
using MyGame.Packages.Contracts.Queries;
using MyGame.Packages.Contracts.Responses;
using System.Text.Json;

namespace MyGame.Packages.QueryHandlers;

public class GetPackageListItemsQueryHandler(IDbContextFactory<MyGameContext> contextFactory) : IQueryHandler<GetPackageListItemsQuery, PaginatedResult<PackageListItem>>
{
    public async ValueTask<PaginatedResult<PackageListItem>> Handle(GetPackageListItemsQuery query, CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var items = await context
            .Packages
            .AsNoTracking()
            .Include(x => x.User)
            .OrderByDescending(x => x.UploadedAt)
            .PaginateAsync(query.PageSize, query.Page, cancellationToken);

        return new PaginatedResult<PackageListItem>
        {
            Items = [..items.Items.Select(x =>
            {
                if (x.PackageJson == null) return null;

                var package = JsonSerializer.Deserialize<Package>(x.PackageJson);
                return new PackageListItem
                {
                    Id = x.Id,
                    Name = x.Name,
                    UploadedOn = x.UploadedAt,
                    UploadedBy = x.User.DisplayName,
                    Rounds = package!.Rounds.Select(round => round.Name).ToList()
                };
            })
            .Where(x => x != null)
            .Select(x => x!)],
            TotalItemsCount = items.TotalItemsCount
        };
    }
}
