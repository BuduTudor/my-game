using Mediator;

namespace MyGame.Packages.Contracts.Commands;

public class DeletePackageCommand(Guid packageId) : ICommand
{
    public Guid PackageId { get; } = packageId;
}
