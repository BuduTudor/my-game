namespace MyGame.Api.Options
{
    public class PasswordHasherOptions
    {
        public int IterationCount { get; set; } = 10000;
        public int SaltSize { get; set; } = 128 / 8;
        public int PasswordSize { get; set; } = 256 / 8;
    }
}
