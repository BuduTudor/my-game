using MyGame.Api.Entities;

namespace MyGame.Api.Models;

public class VotingSessionState
{
    public List<VotingSessionParticipant> Participants { get; set; } = new();
    public List<VotingSessionVote> Votes { get; set; } = new();
    public VoteOption? AutoDecidedOption { get; set; }
}
