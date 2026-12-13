using Ganss.Xss;
using Mediator;
using MyGame.Packages.Contracts.Commands;

namespace MyGame.Packages.CommandHandlers;

public class SanitizeHtmlContentCommandHandler : ICommandHandler<SanitizeHtmlContentCommand>
{
    public async ValueTask<Unit> Handle(SanitizeHtmlContentCommand command, CancellationToken cancellationToken)
    {
        if (!File.Exists(command.FilePath)) return Unit.Value;

        var html = await File.ReadAllTextAsync(command.FilePath, cancellationToken);

        var sanitizer = new HtmlSanitizer();

        var clean = sanitizer.SanitizeDocument(html);

        await File.WriteAllTextAsync(command.FilePath, clean, cancellationToken);

        return Unit.Value;
    }
}