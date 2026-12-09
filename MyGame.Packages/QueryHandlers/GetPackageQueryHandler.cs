using System.Text.Json;
using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Packages.Contracts.Models;
using MyGame.Packages.Contracts.Queries;

namespace MyGame.Packages.QueryHandlers;

public class GetPackageQueryHandler(IDbContextFactory<MyGameContext> contextFactory) : IQueryHandler<GetPackageQuery, Package?>
{
    public async ValueTask<Package?> Handle(GetPackageQuery query, CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var package = await context
            .Packages
            .AsNoTracking()
            .Include(x => x.User)
            .Where(x => x.Id == query.PackageId)
            .FirstOrDefaultAsync(cancellationToken);
        return package?.PackageJson == null ? null : JsonSerializer.Deserialize<Package>(package.PackageJson);
    }
}