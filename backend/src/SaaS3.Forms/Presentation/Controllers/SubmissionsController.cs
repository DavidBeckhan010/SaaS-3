using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Forms.Application.Submissions.Commands;
using SaaS3.Forms.Application.Submissions.Queries;
using SaaS3.Forms.Presentation.DTOs;
using System.Security.Claims;

namespace SaaS3.Forms.Presentation.Controllers;

[ApiController]
[Route("api/forms/{formId:guid}/submissions")]
[Authorize]
public class SubmissionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public SubmissionsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<Result<List<SubmissionItem>>>> GetAll(Guid formId)
    {
        var result = await _mediator.Send(new GetSubmissionsQuery(formId));
        return Ok(result);
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<Result<Guid>>> Submit(
        Guid formId, [FromBody] SubmitFormRequest request)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        Guid? userId = userIdClaim is not null ? Guid.Parse(userIdClaim.Value) : null;
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

        var result = await _mediator.Send(new SubmitFormCommand(formId, request.Values, userId, ip));

        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
