namespace MyGame.Api.Options
{
    public class AppSettings
    {
        public string JwtSecret { get; set; }
        public int JwtExpiry { get; set; }
    }
}
