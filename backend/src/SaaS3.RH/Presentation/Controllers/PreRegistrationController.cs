using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS3.RH.Application.PreRegistration.Commands;
using SaaS3.RH.Application.PreRegistration.Queries;

namespace SaaS3.RH.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PreRegistrationController : ControllerBase
{
    private readonly IMediator _mediator;

    public PreRegistrationController(IMediator mediator) => _mediator = mediator;

    [HttpPost("public")]
    [AllowAnonymous]
    public async Task<IActionResult> CreatePublic([FromBody] CreatePreRegistrationCommand command, CancellationToken ct)
    {
        var cmd = command with { Source = "public" };
        var (ok, value, error) = await _mediator.Send(cmd, ct);
        return ok ? Ok(value) : BadRequest(new { error!.Message });
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateInternal([FromBody] CreatePreRegistrationCommand command, CancellationToken ct)
    {
        var cmd = command with { Source = "internal" };
        var (ok, value, error) = await _mediator.Send(cmd, ct);
        return ok ? Ok(value) : BadRequest(new { error!.Message });
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetPreRegistrations(
        [FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken ct = default)
    {
        var (ok, value, error) = await _mediator.Send(new GetPreRegistrationsQuery(status, page, pageSize), ct);
        return ok ? Ok(value) : BadRequest(new { error!.Message });
    }

    [HttpPost("{id:guid}/approve")]
    [Authorize]
    public async Task<IActionResult> Approve(Guid id, [FromBody] ApprovePreRegistrationCommand command, CancellationToken ct)
    {
        if (id != command.Id) return BadRequest(new { Message = "Id mismatch" });
        var (ok, value, error) = await _mediator.Send(command, ct);
        return ok ? Ok(value) : BadRequest(new { error!.Message });
    }
}
