using System.Security.Cryptography;

namespace MyGame.Api.Services
{
    public class SaltProvider : ISaltProvider
    {
        public byte[] GenerateSalt(int saltSize)
        {
            var randomNumberGenerator = RandomNumberGenerator.Create();
            var size = saltSize;
            var salt = new byte[size];
            randomNumberGenerator.GetBytes(salt);

            return salt;
        }
    }
}
