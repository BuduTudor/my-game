namespace MyGame.Sessions.Hubs;

internal record SessionHubMessage(Guid SessionId, string Name, object Message);
