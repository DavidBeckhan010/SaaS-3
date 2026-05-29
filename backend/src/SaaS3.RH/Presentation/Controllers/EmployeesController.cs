using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS3.RH.Application.Employees.Commands;
using SaaS3.RH.Application.Employees.Queries;

namespace SaaS3.RH.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmployeesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetEmployees(
        [FromQuery] string? search, [FromQuery] string? status,
        [FromQuery] string? type, [FromQuery] Guid? departmentId,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken ct = default)
    {
        var (ok, value, error) = await _mediator.Send(
            new GetEmployeesQuery(search, status, type, departmentId, page, pageSize), ct);
        return ok ? Ok(value) : BadRequest(new { error!.Message });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetEmployeeById(Guid id, CancellationToken ct)
    {
        var (ok, value, error) = await _mediator.Send(new GetEmployeeByIdQuery(id), ct);
        return ok ? Ok(value) : NotFound(new { error!.Message });
    }

    [HttpPost]
    public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeCommand command, CancellationToken ct)
    {
        var (ok, value, error) = await _mediator.Send(command, ct);
        return ok
            ? CreatedAtAction(nameof(GetEmployeeById), new { id = value!.Id }, value)
            : BadRequest(new { error!.Message });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateEmployee(Guid id, [FromBody] UpdateEmployeeCommand command, CancellationToken ct)
    {
        if (id != command.Id) return BadRequest(new { Message = "Id mismatch" });
        var (ok, value, error) = await _mediator.Send(command, ct);
        return ok ? Ok(value) : NotFound(new { error!.Message });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteEmployee(Guid id, CancellationToken ct)
    {
        var (ok, _, error) = await _mediator.Send(new DeleteEmployeeCommand(id), ct);
        return ok ? NoContent() : NotFound(new { error!.Message });
    }
}
