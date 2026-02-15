using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace POS.Module.Inventory.Api.Controllers;

[ApiController]
[Route("api/inventory")]
public class InventoryController : ControllerBase
{
    private readonly IMediator _mediator;

    public InventoryController(IMediator mediator) => _mediator = mediator;

    // Add actions that send MediatR commands/queries to POS.Module.Inventory.Application
}
