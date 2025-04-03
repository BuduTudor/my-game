using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Packages.Contracts.Models;
using MyGame.Packages.Contracts.Queries;
using MyGame.Packages.Contracts.Responses;
using System.Text.Json;

namespace MyGame.Packages.QueryHandlers;

public class GetPackageDetailsQueryHandler(MyGameContext myGameContext) : IQueryHandler<GetPackageDetailsQuery, PackageDetails?>
{
    public async ValueTask<PackageDetails?> Handle(GetPackageDetailsQuery query, CancellationToken cancellationToken)
    {
        var package = await myGameContext
            .Packages
            .AsNoTracking()
            .Include(x => x.User)
            .Where(x => x.Id == query.PackageId)
            .FirstOrDefaultAsync(cancellationToken);
        if (package == null || package.PackageJson == null) return null;

        var packageDetails = JsonSerializer.Deserialize<Package>(package.PackageJson);
        if (packageDetails == null) return null;

        return new PackageDetails
        {
            Id = package.Id,
            Name = package.Name,
            Rounds = [..packageDetails.Rounds.Select(x => new PackageRoundDetails
            {
                Name = x.Name,
                Themes = [..x.Themes.Select(x => x.Name)]
            })],
            UploadedOn = package.UploadedOn,
            UploadedBy = package.User.DisplayName,
            Avatar = package.User.Avatar
        };
    }
}
