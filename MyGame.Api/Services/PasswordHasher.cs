using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.Extensions.Options;
using MyGame.Api.Options;
using System.Security.Cryptography;

namespace MyGame.Api.Services
{
    public class PasswordHasher : IPasswordHasher
    {
        private readonly int _iterationCount;
        private readonly int _saltSize;
        private readonly int _passwordSize;
        private readonly ISaltProvider _saltProvider;

        public PasswordHasher(ISaltProvider saltProvider, IOptions<PasswordHasherOptions> optionsAccessor = null)
        {
            var options = optionsAccessor?.Value ?? new PasswordHasherOptions();
            _iterationCount = options.IterationCount;
            _saltSize = options.SaltSize;
            _passwordSize = options.PasswordSize;
            _saltProvider = saltProvider;
        }

        public string HashPassword(string password)
        {
            var prf = KeyDerivationPrf.HMACSHA256;
            var salt = _saltProvider.GenerateSalt(_saltSize);
            var subkey = KeyDerivation.Pbkdf2(password, salt, KeyDerivationPrf.HMACSHA256, _iterationCount, _passwordSize);
            var result = new byte[12 + salt.Length + subkey.Length];

            WriteInt(result, 0, (uint)prf);
            WriteInt(result, 4, (uint)_iterationCount);
            WriteInt(result, 8, (uint)_saltSize);
            Buffer.BlockCopy(salt, 0, result, 12, salt.Length);
            Buffer.BlockCopy(subkey, 0, result, 12 + salt.Length, subkey.Length);

            return Convert.ToBase64String(result);
        }

        public bool ArePasswordsEqual(string hashedPassword, string providedPassword)
        {
            var hashedBytes = Convert.FromBase64String(hashedPassword);
            var prf = (KeyDerivationPrf)ReadInt(hashedBytes, 0);
            var iterationCount = (int)ReadInt(hashedBytes, 4);
            var saltSize = (int)ReadInt(hashedBytes, 8);
            var passwordSize = hashedBytes.Length - 12 - saltSize;
            var salt = new byte[saltSize];
            Buffer.BlockCopy(hashedBytes, 12, salt, 0, salt.Length);

            var expectedSubkey = new byte[passwordSize];
            Buffer.BlockCopy(hashedBytes, 12 + salt.Length, expectedSubkey, 0, passwordSize);

            var actualSubkey = KeyDerivation.Pbkdf2(providedPassword, salt, prf, iterationCount, passwordSize);

            return CryptographicOperations.FixedTimeEquals(actualSubkey, expectedSubkey);
        }

        private static void WriteInt(byte[] array, int offset, uint value)
        {
            array[offset + 0] = (byte)(value >> 24);
            array[offset + 1] = (byte)(value >> 16);
            array[offset + 2] = (byte)(value >> 8);
            array[offset + 3] = (byte)(value >> 0);
        }

        private static uint ReadInt(byte[] array, int offset)
        {
            return ((uint)(array[offset + 0]) << 24)
                | ((uint)(array[offset + 1]) << 16)
                | ((uint)(array[offset + 2]) << 8)
                | array[offset + 3];
        }
    }
}
