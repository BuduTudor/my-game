namespace MyGame.Api.Services
{
    public interface IPasswordHasher
    {
        string HashPassword(string password);
        bool ArePasswordsEqual(string hashedPassword, string providedPassword);
    }
}
