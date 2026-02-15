using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace POS.Module.Purchasing.Api.Controllers;

[ApiController]
[Route("api/purchasing")]
public class PurchasingController : ControllerBase
{
    private readonly IMediator _mediator;

    public PurchasingController(IMediator mediator) => _mediator = mediator;

    // Add actions that send MediatR commands/queries to POS.Module.Purchasing.Application
}
