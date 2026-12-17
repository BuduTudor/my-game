using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Sessions.Contracts.Queries;
using MyGame.Sessions.Contracts.Responses;

namespace MyGame.Sessions.QueryHandlers;

public class GetSessionDetailsQueryHandler(IDbContextFactory<MyGameContext> contextFactory) : IQueryHandler<GetSessionDetailsQuery, SessionDetails?>
{
    public async ValueTask<SessionDetails?> Handle(GetSessionDetailsQuery query, CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        
        return await context
            .Sessions
            .Where(x => x.Id == query.SessionId)
            .Select(x => new SessionDetails
            {
                Id = x.Id,
                Name = x.Name,
                Showman = new SessionDetailsPlayer
                {
                    Id = x.Showman.Id,
                    Name = x.Showman.NickName,
                    Avatar = x.Showman.Avatar
                },
                Players = x.Players.Select(y => new SessionDetailsPlayer
                {
                    Id = y.Id,
                    Name = y.NickName,
                    Avatar = y.Avatar
                })
                .ToArray(),
                MaximumNumberOfPlayers = x.MaximumNumberOfPlayers,
                CurrentRound = x.CurrentRound,
                TotalRounds = x.TotalRounds,
                PackageName = x.Package.Name
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}