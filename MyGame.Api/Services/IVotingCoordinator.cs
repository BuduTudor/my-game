using MyGame.Api.Models;

namespace MyGame.Api.Services;

public interface IVotingCoordinator
{
    Task ResetStateAsync();
    Task VoteAsync(Guid userId, VoteOption option);
    Task AutoDecideAsync();
    Task JoinAsync(Guid userId);
    Task DisconnectUserAsync(Guid userId);
}
