using MyGame.Infrastructure.Queries;
using MyGame.Packages.Contracts.Responses;

namespace MyGame.Packages.Contracts.Queries;

public class GetPackageListItemsQuery(int page, int pageSize) : PaginatedQuery<PackageListItem>(page, pageSize)
{
}
