using MyGame.Infrastructure.Queries;
using MyGame.Packages.Contracts.Responses;

namespace MyGame.Packages.Contracts.Queries;

public class GetPackageListItemsQuery(int page, int pageSize) : IPaginatedQuery<PackageListItem>
{
    public int Page { get; } = page;
    public int PageSize { get; } = pageSize;
}
