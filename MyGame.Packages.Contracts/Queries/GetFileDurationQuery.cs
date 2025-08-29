using Mediator;

namespace MyGame.Packages.Contracts.Queries;

public class GetFileDurationQuery(string filePath) : IQuery<int?>
{
    public string FilePath { get; } = filePath;
}
