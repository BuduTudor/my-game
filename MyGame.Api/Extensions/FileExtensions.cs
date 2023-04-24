using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace MyGame.Api.Extensions;

public static class FileExtensions
{
    private static readonly SHA256 _sha256 = SHA256.Create();

    public static string ComputeHash(this string filePath)
    {
        using var stream = File.OpenRead(filePath);

        var hash = new StringBuilder();
        foreach (byte hashByte in _sha256.ComputeHash(stream))
        {
            hash.Append(hashByte.ToString("x2"));
        }

        return hash.ToString();
    }
}
