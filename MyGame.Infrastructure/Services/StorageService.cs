using Microsoft.Extensions.Options;
using MyGame.Infrastructure.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace MyGame.Infrastructure.Services;

internal class StorageService(IOptions<StorageOptions> storageOptions) : IStorageService
{

    public async Task<string> SaveFileAsync(string path, string fileName, Stream file)
    {
        var directory = Path.Combine(storageOptions.Value.Path, path);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var fullPath = Path.Combine(directory, fileName);
        await using var stream = File.Create(fullPath);
        await file.CopyToAsync(stream);

        return fullPath;
    }

    public string ComputeHash(string filePath)
    {
        using var stream = File.OpenRead(filePath);

        return ComputeHash(stream);
    }

    public string ComputeHash(Stream stream)
    {
        var hash = new StringBuilder();
        using var sha256 = SHA256.Create();
        foreach (byte hashByte in sha256.ComputeHash(stream))
        {
            hash.Append(hashByte.ToString("x2"));
        }

        return hash.ToString();
    }

    public void DeleteDirectory(string directory)
    {
        if (!Directory.Exists(directory) || !directory.StartsWith(storageOptions.Value.Path)) return;

        Directory.Delete(directory, true);
    }

    public void DeleteFile(string filePath)
    {
        if (!File.Exists(filePath) || !filePath.StartsWith(storageOptions.Value.Path)) return;

        File.Delete(filePath);
    }

    public string GetFullPath(string filePath)
    {
        return Path.Combine(storageOptions.Value.Path, filePath);
    }
}
