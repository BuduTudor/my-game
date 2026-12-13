using Mediator;

namespace MyGame.Packages.Contracts.Commands;

public class SanitizeHtmlContentCommand(string filePath) : ICommand
{
    public string FilePath { get; } = filePath;
}