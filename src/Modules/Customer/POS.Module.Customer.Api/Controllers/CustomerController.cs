using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace POS.Module.Customer.Api.Controllers;

[ApiController]
[Route("api/customer")]
public class CustomerController : ControllerBase
{
    private readonly IMediator _mediator;

    public CustomerController(IMediator mediator) => _mediator = mediator;

    // Add actions that send MediatR commands/queries to POS.Module.Customer.Application
}
