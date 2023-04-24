using System.Text.Json.Serialization;

namespace MyGame.Api.Models;

public class VotingSessionVote
{
    public Guid UserId { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public VoteOption VoteOption { get; set; }
}
