using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace POS.Module.Identity.Api.Controllers;

[ApiController]
[Route("api/identity")]
public class IdentityController : ControllerBase
{
    private readonly IMediator _mediator;

    public IdentityController(IMediator mediator) => _mediator = mediator;

    // Add actions that send MediatR commands/queries to POS.Module.Identity.Application
}
