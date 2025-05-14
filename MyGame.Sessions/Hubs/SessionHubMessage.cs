namespace MyGame.Sessions.Hubs;

public record SessionHubMessage(Guid SessionId, string Name, object Message);
