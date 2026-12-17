using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Sessions.Contracts.Queries;
using MyGame.Sessions.Contracts.Responses;

namespace MyGame.Sessions.QueryHandlers;

public class GetActiveSessionsListQueryHandler(IDbContextFactory<MyGameContext> contextFactory) : IQueryHandler<GetActiveSessionsListQuery, SessionListItem[]>
{
    public async ValueTask<SessionListItem[]> Handle(GetActiveSessionsListQuery query, CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        return await context
            .Sessions
            .AsNoTracking()
            .Where(x => x.FinishedAt == null)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new SessionListItem
            {
                Id = x.Id,
                Name = x.Name
            })
            .ToArrayAsync(cancellationToken);
    }
}