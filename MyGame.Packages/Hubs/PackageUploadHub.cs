using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace MyGame.Packages.Hubs;

[Authorize]
public class PackageUploadHub : Hub
{
}
