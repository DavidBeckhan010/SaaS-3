using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS3.Core.Application.Permissions.Queries;

namespace SaaS3.Core.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PermissionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PermissionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetPermissions([FromQuery] string? module, CancellationToken ct)
    {
        var (isSuccess, value, error) = await _mediator.Send(new GetPermissionsQuery(module), ct);
        return isSuccess ? Ok(value) : BadRequest(new { error!.Message });
    }
}
