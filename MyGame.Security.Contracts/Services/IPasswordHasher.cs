namespace MyGame.Security.Contracts.Services;

public interface IPasswordHasher
{
    string HashPassword(string password);
    bool ArePasswordsEqual(string hashedPassword, string providedPassword);
}
