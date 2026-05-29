using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS3.Core.Application.ActivityLogs.Queries;

namespace SaaS3.Core.Presentation.Controllers;

[ApiController]
[Route("api/activity-logs")]
[Authorize]
public class ActivityLogsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ActivityLogsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetActivityLogs(
        [FromQuery] string? module,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var (isSuccess, value, error) = await _mediator.Send(
            new GetActivityLogsQuery(module, page, pageSize), ct);

        return isSuccess ? Ok(value) : BadRequest(new { error!.Message });
    }
}
