using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MyGame.Api.DataAccess;
using MyGame.Api.Exceptions;
using MyGame.Api.Extensions;
using MyGame.Api.Jobs;
using MyGame.Api.Models;
using MyGame.Api.Options;
using Quartz;
using System.Security.Cryptography;
using System.Text;

namespace MyGame.Api.Controllers;

[Route("api/packages")]
[ApiController]
[Authorize]
public class PackagesController : ControllerBase
{
    private readonly ILogger<PackagesController> _logger;
    private readonly ISchedulerFactory _schedulerFactory;
    private readonly MyGameContext _myGameContext;
    private readonly StorageOptions _storageOptions;
    private readonly SHA256 _sha256 = SHA256.Create();

    public PackagesController(
        ILogger<PackagesController> logger,
        ISchedulerFactory schedulerFactory,
        MyGameContext myGameContext,
        IOptions<StorageOptions>? storageOptions = null)
    {
        _logger = logger;
        _schedulerFactory = schedulerFactory;
        _myGameContext = myGameContext;
        _storageOptions = storageOptions?.Value ?? new StorageOptions();
    }

    [HttpPost]
    [DisableRequestSizeLimit, RequestFormLimits(MultipartBodyLengthLimit = int.MaxValue, ValueLengthLimit = int.MaxValue)]
    public async Task<IActionResult> ImportPackage(CancellationToken cancellationToken)
    {
        var userId = User.GetId();
        if (userId == null) return Unauthorized();

        var filePath = Path.GetTempFileName();

        try
        {
            var form = await Request.ReadFormAsync().ConfigureAwait(false);
            if (!form.Files.Any()) return BadRequest();

            var packageName = form["name"].ToString();

            if (string.IsNullOrWhiteSpace(packageName)) return BadRequest();

            using (var stream = System.IO.File.Create(filePath))
            {
                await form.Files[0].CopyToAsync(stream, cancellationToken).ConfigureAwait(false);
            }

            await CheckExistingPackageAsync(packageName, filePath, cancellationToken).ConfigureAwait(false);

            var packageId = Guid.NewGuid();
            var job = JobBuilder.Create<ImportPackageJob>()
                .WithIdentity("name", packageId.ToString())
                .UsingJobData("packageId", packageId)
                .UsingJobData("packageName", packageName)
                .UsingJobData("packagePath", filePath)
                .UsingJobData("userId", userId.Value)
                .Build();
            var trigger = TriggerBuilder.Create()
                .WithIdentity("name", packageId.ToString())
                .WithSimpleSchedule()
                .StartNow()
                .Build();

            var scheduler = await _schedulerFactory.GetScheduler();
            await scheduler.ScheduleJob(job, trigger).ConfigureAwait(false);
            //var package = await _packageImporter.ImportAsync(filePath, packageName, userId.Value, cancellationToken).ConfigureAwait(false);

            return Ok(packageId);
        }
        catch (PackageNameAlreadyExistsException)
        {
            return StatusCode(StatusCodes.Status409Conflict, new { PackageNameConflict = true });
        }
        catch (PackageChecksumAlreadyExistsException ex)
        {
            return StatusCode(StatusCodes.Status409Conflict, new { PacckageChecksumConflict = true, PackageName = ex.Name });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Could not import a new package");
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetPackages(CancellationToken cancellationToken, [FromQuery] int pageSize = 10, [FromQuery] int page = 1)
    {
        var baseQuery = _myGameContext
            .Packages
            .AsNoTracking()
            .Include(x => x.UploadedByUser)
            .OrderByDescending(x => x.UploadedOn);
        var totalItemsCount = await baseQuery.CountAsync(cancellationToken).ConfigureAwait(false);

        var lastPossiblePage = totalItemsCount / pageSize;
        var currentPage = Math.Min(Math.Max(1, page), lastPossiblePage);

        var items = await baseQuery.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken).ConfigureAwait(false);

        Response.Headers.Add("Access-Control-Expose-Headers", "X-Pagination");
        Response.Headers.Add("X-Pagination", totalItemsCount.ToString());

        return Ok(items.Select(x => x.ToPackageListInfo()).ToList());
    }

    [HttpGet("{packageId}")]
    public async Task<ActionResult<PackageDetailsInfo>> GetPackageByIdAsync([FromRoute] Guid packageId, CancellationToken cancellationToken)
    {
        var package = await _myGameContext.Packages
            .Include(x => x.UploadedByUser)
            .FirstOrDefaultAsync(x => x.Id == packageId, cancellationToken)
            .ConfigureAwait(false);
        if (package == null)
        {
            return NotFound();
        }

        return Ok(package.ToPackageDetailsInfo());
    }

    [HttpDelete("{packageId}")]
    public async Task<IActionResult> DeletePackage(Guid packageId, CancellationToken cancellationToken)
    {
        var package = await _myGameContext.Packages.FirstOrDefaultAsync(x => x.Id == packageId, cancellationToken).ConfigureAwait(false);
        if (package != null)
        {
            var path = Path.Combine(_storageOptions.Path, package.Id.ToString());
            if (Directory.Exists(path))
            {
                Directory.Delete(path, true);
            }

            _myGameContext.Remove(package);
            await _myGameContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        return Ok();
    }

    private async Task CheckExistingPackageAsync(string packageName, string packagePath, CancellationToken cancellationToken)
    {
        var existingPackageByName = await _myGameContext.Packages.FirstOrDefaultAsync(x => x.Name == packageName, cancellationToken).ConfigureAwait(false);
        if (existingPackageByName != null) throw new PackageNameAlreadyExistsException();

        var checksum = GetHashSha256(packagePath);
        var existingPackage = await _myGameContext.Packages.FirstOrDefaultAsync(x => x.Checksum == checksum, cancellationToken).ConfigureAwait(false);
        if (existingPackage != null) throw new PackageChecksumAlreadyExistsException(existingPackage.Name);
    }

    private string GetHashSha256(string path)
    {
        using var stream = System.IO.File.OpenRead(path);

        var hash = new StringBuilder();
        foreach (byte hashByte in _sha256.ComputeHash(stream))
        {
            hash.Append(hashByte.ToString("x2"));
        }

        return hash.ToString();
    }
}
