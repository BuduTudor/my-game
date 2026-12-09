using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Packages.Contracts.Models;
using MyGame.Packages.Contracts.Queries;
using MyGame.Packages.Contracts.Responses;
using System.Text.Json;

namespace MyGame.Packages.QueryHandlers;

public class GetPackageDetailsQueryHandler(IDbContextFactory<MyGameContext> contextFactory) : IQueryHandler<GetPackageDetailsQuery, PackageDetails?>
{
    public async ValueTask<PackageDetails?> Handle(GetPackageDetailsQuery query, CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var package = await context
            .Packages
            .AsNoTracking()
            .Include(x => x.User)
            .Where(x => x.Id == query.PackageId)
            .FirstOrDefaultAsync(cancellationToken);
        if (package?.PackageJson == null) return null;

        var packageDetails = JsonSerializer.Deserialize<Package>(package.PackageJson);
        if (packageDetails == null) return null;

        return new PackageDetails
        {
            Id = package.Id,
            Name = package.Name,
            Rounds = [..packageDetails.Rounds.Select(x => new PackageRoundDetails
            {
                Name = x.Name,
                Themes = [..x.Themes.Select(theme => theme.Name)]
            })],
            UploadedOn = package.UploadedAt,
            UploadedBy = package.User.DisplayName,
            Avatar = package.User.Avatar
        };
    }
}
