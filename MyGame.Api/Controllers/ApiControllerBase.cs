using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace MyGame.Api.Controllers;

public abstract class ApiControllerBase(IMediator mediator) : ControllerBase
{
    protected IMediator Mediator { get; } = mediator;
}
