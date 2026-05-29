using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS3.RH.Application.Onboarding.Commands;
using SaaS3.RH.Application.Onboarding.Queries;

namespace SaaS3.RH.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OnboardingController : ControllerBase
{
    private readonly IMediator _mediator;

    public OnboardingController(IMediator mediator) => _mediator = mediator;

    [HttpGet("templates")]
    public async Task<IActionResult> GetTemplates(CancellationToken ct)
    {
        var (ok, value, error) = await _mediator.Send(new GetOnboardingTemplatesQuery(), ct);
        return ok ? Ok(value) : BadRequest(new { error!.Message });
    }

    [HttpPost("templates")]
    public async Task<IActionResult> CreateTemplate([FromBody] CreateOnboardingTemplateCommand command, CancellationToken ct)
    {
        var (ok, value, error) = await _mediator.Send(command, ct);
        return ok ? Ok(value) : BadRequest(new { error!.Message });
    }

    [HttpPost("steps")]
    public async Task<IActionResult> AddStep([FromBody] AddOnboardingStepCommand command, CancellationToken ct)
    {
        var (ok, value, error) = await _mediator.Send(command, ct);
        return ok ? Ok(value) : BadRequest(new { error!.Message });
    }
}
