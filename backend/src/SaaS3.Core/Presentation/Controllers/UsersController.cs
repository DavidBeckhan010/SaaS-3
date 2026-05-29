using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Application.Users.Commands;
using SaaS3.Core.Application.Users.Queries;

namespace SaaS3.Core.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers(
        [FromQuery] string? search,
        [FromQuery] Guid? departmentId,
        [FromQuery] bool? isActive,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var (isSuccess, value, error) = await _mediator.Send(
            new GetUsersQuery(search, departmentId, isActive, page, pageSize), ct);

        return isSuccess ? Ok(value) : BadRequest(new { error!.Message });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetUserById(Guid id, CancellationToken ct)
    {
        var (isSuccess, value, error) = await _mediator.Send(new GetUserByIdQuery(id), ct);
        return isSuccess ? Ok(value) : NotFound(new { error!.Message });
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand command, CancellationToken ct)
    {
        var (isSuccess, value, error) = await _mediator.Send(command, ct);

        if (isSuccess)
            return CreatedAtAction(nameof(GetUserById), new { id = value!.Id }, value);

        return error!.Code switch
        {
            "CONFLICT" => Conflict(new { error.Message }),
            _ => BadRequest(new { error.Message })
        };
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserCommand command, CancellationToken ct)
    {
        if (id != command.Id)
            return BadRequest(new { Message = "Id mismatch" });

        var (isSuccess, value, error) = await _mediator.Send(command, ct);
        return isSuccess ? Ok(value) : NotFound(new { error!.Message });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteUser(Guid id, CancellationToken ct)
    {
        var (isSuccess, _, error) = await _mediator.Send(new DeleteUserCommand(id), ct);
        return isSuccess ? NoContent() : NotFound(new { error!.Message });
    }
}
