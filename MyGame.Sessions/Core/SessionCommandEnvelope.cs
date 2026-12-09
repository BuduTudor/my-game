using MyGame.Security.Contracts.Models;
using MyGame.Security.Contracts.Services;

namespace MyGame.Sessions.Core;

public sealed record SessionCommandEnvelope(
    object Command,
    UserContextData User,
    TaskCompletionSource<object?>? Response = null)
{
    public static SessionCommandEnvelope Create(object command, IUserContext userContext, TaskCompletionSource<object?>? response = null)
    {
        return new SessionCommandEnvelope(
            command,
            new UserContextData
            {
                Id = userContext.Id,
                Username = userContext.Username
            },
            response);
    }
}
