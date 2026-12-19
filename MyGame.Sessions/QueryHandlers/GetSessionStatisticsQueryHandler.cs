using System.Text.Json;
using Mediator;
using Microsoft.EntityFrameworkCore;
using MyGame.Database;
using MyGame.Sessions.Contracts.Events;
using MyGame.Sessions.Contracts.Models;
using MyGame.Sessions.Contracts.Queries;
using MyGame.Sessions.Contracts.Responses;

namespace MyGame.Sessions.QueryHandlers;

public class GetSessionStatisticsQueryHandler(IDbContextFactory<MyGameContext> contextFactory) : IQueryHandler<GetSessionStatisticsQuery, SessionStatistics?>
{
    public async ValueTask<SessionStatistics?> Handle(GetSessionStatisticsQuery query, CancellationToken cancellationToken)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var session = await context
            .Sessions
            .AsNoTracking()
            .Where(x => x.Id == query.SessionId)
            .Include(x => x.GameState)
            .Include(x => x.Showman)
            .Include(x => x.Players)
            .FirstOrDefaultAsync(cancellationToken);
        if (session == null) return null;

        SessionGameState? gameState = null;
        try
        {
            gameState = JsonSerializer.Deserialize<SessionGameState>(session.GameState.Json);
        }
        catch (JsonException)
        {
        }

        var answeredEvents = await context
            .SessionEvents
            .AsNoTracking()
            .Where(x => x.SessionId == query.SessionId && x.Name == nameof(QuestionAnswered))
            .ToListAsync(cancellationToken);

        var statsByPlayer = new Dictionary<Guid, PlayerStats>();
        foreach (var eventEntity in answeredEvents)
        {
            var answered = JsonSerializer.Deserialize<QuestionAnswered>(eventEntity.Data);
            if (answered?.PlayerId is not { } playerId) continue;

            if (!statsByPlayer.TryGetValue(playerId, out var stats))
            {
                stats = new PlayerStats();
                statsByPlayer[playerId] = stats;
            }

            if (answered.Correct)
                stats.CorrectAnswers++;
            else
                stats.IncorrectAnswers++;

            if (answered.Change >= 0)
                stats.PointsGained += answered.Change;
            else
                stats.PointsLost += -answered.Change;
        }

        var players = new SessionPlayerStatistics[session.Players.Count];
        for (var i = 0; i < players.Length; i++)
        {
            var player = session.Players.ElementAt(i);
            statsByPlayer.TryGetValue(player.Id, out var stats);

            players[i] = new SessionPlayerStatistics
            {
                PlayerId = player.Id,
                Name = player.NickName,
                Avatar = player.Avatar,
                CorrectAnswers = stats?.CorrectAnswers ?? 0,
                IncorrectAnswers = stats?.IncorrectAnswers ?? 0,
                PointsGained = stats?.PointsGained ?? 0,
                PointsLost = stats?.PointsLost ?? 0,
                FinalScore = gameState?.Players.FirstOrDefault(x => x.Id == player.Id)?.Score ?? 0,
            };
            players[i].ShowmanAdjustment = players[i].FinalScore - players[i].PointsGained + players[i].PointsLost;
        }

        return new SessionStatistics { Players = players };
    }

    private sealed class PlayerStats
    {
        public int CorrectAnswers;
        public int IncorrectAnswers;
        public int PointsGained;
        public int PointsLost;
    }
}
