namespace MyGame.Api.Services
{
    public interface ISaltProvider
    {
        byte[] GenerateSalt(int saltSize);
    }
}
