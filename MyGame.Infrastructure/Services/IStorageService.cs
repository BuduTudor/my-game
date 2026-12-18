namespace MyGame.Infrastructure.Services;

public interface IStorageService
{
    Task<string> SaveFileAsync(string path, string fileName, Stream file);
    string ComputeHash(string filePath);
    string ComputeHash(Stream stream);
    void DeleteDirectory(string directory);
    void DeleteFile(string filePath);
    string GetFullPath(string filePath);
}
