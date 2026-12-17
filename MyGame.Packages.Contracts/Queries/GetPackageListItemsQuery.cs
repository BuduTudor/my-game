using Mediator;
using MyGame.Packages.Contracts.Responses;

namespace MyGame.Packages.Contracts.Queries;

public class GetPackageListItemsQuery : IQuery<PackageListItem[]>;