using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGame.Packages.Contracts.Commands;
using MyGame.Packages.Contracts.Queries;
using MyGame.Packages.Contracts.Responses;
using MyGame.Security.Contracts.Models;

namespace MyGame.Api.Controllers;

[Route("api/packages")]
[ApiController]
[Authorize]
public class PackagesController(IMediator mediator) : ApiControllerBase(mediator)
{
    [HttpPost]
    [DisableRequestSizeLimit, RequestFormLimits(MultipartBodyLengthLimit = int.MaxValue, ValueLengthLimit = int.MaxValue)]
    public async Task<ActionResult<Guid>> ImportPackage(CancellationToken cancellationToken)
    {
        var form = await Request.ReadFormAsync(cancellationToken);
        if (!form.Files.Any()) return BadRequest();

        var command = new ImportPackageCommand
        {
            Name = form["name"].ToString(),
            File = form.Files[0]
        };

        return await Mediator.Send(command, cancellationToken);
    }

    [HttpGet]
    public async Task<ActionResult<ICollection<PackageListItem>>> GetPackages([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        return await PaginateAsync(new GetPackageListItemsQuery(page, pageSize), cancellationToken);
    }

    [HttpGet("{packageId:guid}")]
    public async Task<ActionResult<PackageDetails>> GetPackageByIdAsync([FromRoute] Guid packageId, CancellationToken cancellationToken)
    {
        var package = await Mediator.Send(new GetPackageDetailsQuery(packageId), cancellationToken);
        if (package == null)
        {
            return NotFound();
        }

        return package;
    }

    [HttpDelete("{packageId:guid}")]
    [Authorize(Policy = Policies.AdministratorPrivileges)]
    public async Task<IActionResult> DeletePackage(Guid packageId, CancellationToken cancellationToken)
    {
        await Mediator.Send(new DeletePackageCommand(packageId), cancellationToken);

        return NoContent();
    }
}
