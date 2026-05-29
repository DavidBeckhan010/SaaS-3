using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Application.Roles.Commands;
using SaaS3.Core.Application.Roles.Queries;

namespace SaaS3.Core.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RolesController : ControllerBase
{
    private readonly IMediator _mediator;

    public RolesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetRoles(CancellationToken ct)
    {
        var (isSuccess, value, error) = await _mediator.Send(new GetRolesQuery(), ct);
        return isSuccess ? Ok(value) : BadRequest(new { error!.Message });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetRoleById(Guid id, CancellationToken ct)
    {
        var (isSuccess, value, error) = await _mediator.Send(new GetRoleByIdQuery(id), ct);
        return isSuccess ? Ok(value) : NotFound(new { error!.Message });
    }

    [HttpPost]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleCommand command, CancellationToken ct)
    {
        var (isSuccess, value, error) = await _mediator.Send(command, ct);

        if (isSuccess)
            return CreatedAtAction(nameof(GetRoleById), new { id = value!.Id }, value);

        return error!.Code switch
        {
            "CONFLICT" => Conflict(new { error.Message }),
            _ => BadRequest(new { error.Message })
        };
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateRole(Guid id, [FromBody] UpdateRoleCommand command, CancellationToken ct)
    {
        if (id != command.Id)
            return BadRequest(new { Message = "Id mismatch" });

        var (isSuccess, value, error) = await _mediator.Send(command, ct);
        return isSuccess ? Ok(value) : NotFound(new { error!.Message });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteRole(Guid id, CancellationToken ct)
    {
        var (isSuccess, _, error) = await _mediator.Send(new DeleteRoleCommand(id), ct);
        return isSuccess ? NoContent() : BadRequest(new { error!.Message });
    }
}
