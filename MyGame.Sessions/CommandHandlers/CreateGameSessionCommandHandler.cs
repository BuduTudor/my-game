using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Database.Entities;
using MyGame.Sessions.Contracts.Commands;
using MyGame.Sessions.Contracts.Models;
using System.Text.Json;
using MyGame.Packages.Contracts.Queries;
using MyGame.Security.Contracts.Services;
using MyGame.Sessions.Core;

namespace MyGame.Sessions.CommandHandlers;

public class CreateGameSessionCommandHandler(
    IDbContextFactory<MyGameContext> contextFactory,
    IMediator mediator,
    IUserContext userContext) : ICommandHandler<CreateGameSessionCommand, Guid>
{
    public async ValueTask<Guid> Handle(CreateGameSessionCommand command, CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var package = await mediator.Send(new GetPackageQuery(command.PackageId), cancellationToken) ?? throw new Exception("Package not found");
        var showman = await context.Users.AsNoTracking().Where(x => x.Id == userContext.Id).FirstOrDefaultAsync(cancellationToken) ?? throw new Exception("Showman not found");

        var state = new SessionGameState
        {
            Showman = new SessionParticipant
            {
                Id = showman.Id,
                DisplayName = showman.DisplayName,
                Avatar = showman.Avatar
            },
            Players = [],
            MaximumNumberOfPlayers = command.MaximumNumberOfPlayers,
            RunningState = SessionRunningState.NotStarted,
            PlayAreaState = SessionPlayAreaState.Empty,
            CurrentRound = 0
        };
        
        var sessionEntity = new SessionEntity
        {
            Id = Guid.NewGuid(),
            Name = command.Name,
            CreatedAt = DateTimeOffset.UtcNow,
            MaximumNumberOfPlayers = command.MaximumNumberOfPlayers,
            CurrentRound = 1,
            TotalRounds = package.Rounds.Count,
            ShowmanId = userContext.Id,
            PackageId = command.PackageId
        };
        
        sessionEntity.GameState = new SessionGameStateEntity
        {
            SessionId = sessionEntity.Id,
            Json = JsonSerializer.Serialize(state),
            Name = typeof(SessionNotStartedState).GetStateName()
        };

        await context.Sessions.AddAsync(sessionEntity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return sessionEntity.Id;
    }
}
