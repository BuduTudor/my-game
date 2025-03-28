namespace MyGame.Security.Contracts.Configuration;

public class SecurityOptions
{
    public string JwtSecret { get; set; } = string.Empty;
    public int JwtExpiry { get; set; }
    public int IterationCount { get; set; } = 20000;
    public int SaltSize { get; set; } = 128 / 8;
    public int PasswordSize { get; set; } = 256 / 8;
}
