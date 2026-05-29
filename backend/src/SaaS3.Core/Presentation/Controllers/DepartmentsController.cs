using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Application.Departments.Commands;
using SaaS3.Core.Application.Departments.Queries;

namespace SaaS3.Core.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DepartmentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public DepartmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetDepartments(CancellationToken ct)
    {
        var (isSuccess, value, error) = await _mediator.Send(new GetDepartmentsQuery(), ct);
        return isSuccess ? Ok(value) : BadRequest(new { error!.Message });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetDepartmentById(Guid id, CancellationToken ct)
    {
        var (isSuccess, value, error) = await _mediator.Send(new GetDepartmentByIdQuery(id), ct);
        return isSuccess ? Ok(value) : NotFound(new { error!.Message });
    }

    [HttpPost]
    public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentCommand command, CancellationToken ct)
    {
        var (isSuccess, value, error) = await _mediator.Send(command, ct);

        if (isSuccess)
            return CreatedAtAction(nameof(GetDepartmentById), new { id = value!.Id }, value);

        return error!.Code switch
        {
            "CONFLICT" => Conflict(new { error.Message }),
            _ => BadRequest(new { error.Message })
        };
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateDepartment(Guid id, [FromBody] UpdateDepartmentCommand command, CancellationToken ct)
    {
        if (id != command.Id)
            return BadRequest(new { Message = "Id mismatch" });

        var (isSuccess, value, error) = await _mediator.Send(command, ct);
        return isSuccess ? Ok(value) : NotFound(new { error!.Message });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteDepartment(Guid id, CancellationToken ct)
    {
        var (isSuccess, _, error) = await _mediator.Send(new DeleteDepartmentCommand(id), ct);
        return isSuccess ? NoContent() : BadRequest(new { error!.Message });
    }
}
