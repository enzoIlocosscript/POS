using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace POS.Module.Sales.Api.Controllers;

[ApiController]
[Route("api/sales")]
public class SalesController : ControllerBase
{
    private readonly IMediator _mediator;

    public SalesController(IMediator mediator) => _mediator = mediator;

    // Add actions that send MediatR commands/queries to POS.Module.Sales.Application
}
