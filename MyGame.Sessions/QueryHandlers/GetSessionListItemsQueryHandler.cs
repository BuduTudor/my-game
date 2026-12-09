using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Infrastructure.Extensions;
using MyGame.Infrastructure.Responses;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Contracts.Queries;
using MyGame.Sessions.Contracts.Responses;

namespace MyGame.Sessions.QueryHandlers;

public class GetSessionListItemsQueryHandler(IDbContextFactory<MyGameContext> contextFactory, IUserContext userContext) : IQueryHandler<GetSessionListItemsQuery, PaginatedResult<SessionListItem>>
{
    public async ValueTask<PaginatedResult<SessionListItem>> Handle(GetSessionListItemsQuery query, CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var items = await context
            .Sessions
            .AsNoTracking()
            .Include(x => x.Players)
            .Include(x => x.Showman)
            .OrderByDescending(x => x.CreatedAt)
            .PaginateAsync(query.PageSize, query.Page, cancellationToken);

        return new PaginatedResult<SessionListItem>
        {
            Items = [
                ..items.Items.Select(session => new SessionListItem
                {
                    Id = session.Id,
                    Name = session.Name,
                    CreatedOn = session.CreatedAt,
                    FinishedOn = session.FinishedAt,
                    MaximumNumberOfPlayers = session.MaximumNumberOfPlayers,
                    CurrentRound = session.CurrentRound,
                    TotalRounds = session.TotalRounds,
                    Showman = session.Showman.DisplayName,
                    Players = session.Players.Select(x => x.DisplayName).ToList(),
                    CanJoin = session.FinishedAt == null &&
                        (
                            session.ShowmanId == userContext.Id ||
                            session.Players.Count < session.MaximumNumberOfPlayers ||
                            session.Players.Any(x => x.Id == userContext.Id)
                        )
                })
            ],
            TotalItemsCount = items.TotalItemsCount
        };
    }
}
