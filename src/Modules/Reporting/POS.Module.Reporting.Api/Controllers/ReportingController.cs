using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace POS.Module.Reporting.Api.Controllers;

[ApiController]
[Route("api/reporting")]
public class ReportingController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReportingController(IMediator mediator) => _mediator = mediator;

    // Add actions that send MediatR commands/queries to POS.Module.Reporting.Application
}
