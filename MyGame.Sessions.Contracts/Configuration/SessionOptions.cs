namespace MyGame.Sessions.Contracts.Configuration;

public class SessionOptions
{
    // Defaults keep the app runnable when the configuration section is missing
    // entirely, instead of silently starting zero workers.
    public int HubWritersCount { get; set; } = 1;
    public int SessionHandlersCount { get; set; } = 1;
}
