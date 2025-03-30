using Mediator;
using MyGame.Packages.Contracts.Responses;

namespace MyGame.Packages.Contracts.Queries;

public class GetPackageDetailsQuery(Guid packageId) : IQuery<PackageDetails?>
{
    public Guid PackageId { get; } = packageId;
}
