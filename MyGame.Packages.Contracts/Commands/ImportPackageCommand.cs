using Mediator;
using Microsoft.AspNetCore.Http;

namespace MyGame.Packages.Contracts.Commands;

public class ImportPackageCommand : ICommand<Guid>
{
    public required string Name { get; init; }
    public required IFormFile File { get; init; }
}
