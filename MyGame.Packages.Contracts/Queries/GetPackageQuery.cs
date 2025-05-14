using Mediator;
using MyGame.Packages.Contracts.Models;

namespace MyGame.Packages.Contracts.Queries;

public class GetPackageQuery(Guid packageId) : IQuery<Package?>
{
    public Guid PackageId { get; } = packageId;
}