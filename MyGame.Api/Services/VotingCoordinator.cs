using Microsoft.AspNetCore.SignalR;
using MyGame.Api.DataAccess;
using MyGame.Api.Hubs;
using MyGame.Api.Models;
using System.Security.Cryptography;

namespace MyGame.Api.Services;

public class VotingCoordinator : IVotingCoordinator
{
    private static readonly VotingSessionState _state = new();
    private readonly MyGameContext _myGameContext;
    private readonly IHubContext<VotingHub> _votingHub;

    public VotingCoordinator(MyGameContext myGameContext, IHubContext<VotingHub> votingHub)
    {
        _myGameContext = myGameContext;
        _votingHub = votingHub;
    }

    public async Task ResetStateAsync()
    {
        _state.Votes.Clear();
        _state.AutoDecidedOption = null;
        await SendVotesAsync();
    }

    public async Task AutoDecideAsync()
    {
        var leftVotes = 0;
        var rightVotes = 0;

        for (var i = 0; i < 10001; ++i)
        {
            var randomNumber = RandomNumberGenerator.GetInt32(2);
            if (randomNumber == 0)
            {
                ++leftVotes;
            }
            else
            {
                ++rightVotes;
            }
        }

        _state.AutoDecidedOption = leftVotes > rightVotes ? VoteOption.Left : VoteOption.Right;

        await SendVotesAsync();
    }

    public async Task DisconnectUserAsync(Guid userId)
    {
        var user = _state.Participants.FirstOrDefault(x => x.Id == userId);
        if (user != null)
        {
            _state.Participants.Remove(user);
        }

        foreach (var vote in _state.Votes.Where(x => x.UserId == userId).ToList())
        {
            _state.Votes.Remove(vote);
        }

        await SendPlayersAsync();
        await SendVotesAsync();
    }

    public async Task JoinAsync(Guid userId)
    {
        if (_state.Participants.Any(x => x.Id == userId)) return;

        var user = _myGameContext.Users.FirstOrDefault(x => x.Id == userId);
        if (user == null) return;

        _state.Participants.Add(new VotingSessionParticipant
        {
            Id = userId,
            Avatar = user.Avatar,
            NickName = user.DisplayName
        });
        await SendPlayersAsync();
        await SendVotesAsync();
    }

    public async Task VoteAsync(Guid userId, VoteOption option)
    {
        if (_state.AutoDecidedOption != null) return;

        var existingVote = _state.Votes.FirstOrDefault(x => x.UserId == userId);
        if (existingVote != null)
        {
            existingVote.VoteOption = option;
        }
        else
        {
            _state.Votes.Add(new VotingSessionVote { UserId = userId, VoteOption = option });
        }

        await SendVotesAsync();
    }

    private async Task SendPlayersAsync()
    {
        await _votingHub.Clients.All.SendAsync("Players", _state.Participants);
    }

    private async Task SendVotesAsync()
    {
        await _votingHub.Clients.All.SendAsync("Votes", new
        {
            _state.Votes,
            AutoDecidedOption = _state.AutoDecidedOption?.ToString(),
        });
    }
}
