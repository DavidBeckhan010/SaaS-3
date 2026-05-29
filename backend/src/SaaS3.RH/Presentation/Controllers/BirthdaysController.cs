using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS3.RH.Application.Birthdays.Queries;

namespace SaaS3.RH.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BirthdaysController : ControllerBase
{
    private readonly IMediator _mediator;

    public BirthdaysController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetBirthdays([FromQuery] int? month, CancellationToken ct)
    {
        var (ok, value, error) = await _mediator.Send(new GetBirthdaysQuery(month), ct);
        return ok ? Ok(value) : BadRequest(new { error!.Message });
    }
}
