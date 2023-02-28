namespace MyGame.Api.Options;

public class AppSettings
{
    public string JwtSecret { get; set; } = string.Empty;
    public int JwtExpiry { get; set; }
}
