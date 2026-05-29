using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Core.Application.Auth.Commands;
using SaaS3.Core.Application.Auth.Queries;
using System.Security.Claims;

namespace SaaS3.Core.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken ct)
    {
        var (isSuccess, value, error) = await _mediator.Send(command, ct);

        if (isSuccess)
            return Ok(value);

        return error!.Code switch
        {
            "UNAUTHORIZED" => Unauthorized(new { error.Message }),
            _ => BadRequest(new { error.Message })
        };
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command, CancellationToken ct)
    {
        var (isSuccess, value, error) = await _mediator.Send(command, ct);

        if (isSuccess)
            return CreatedAtAction(nameof(Register), new { id = value!.User.Id }, value);

        return error!.Code switch
        {
            "CONFLICT" => Conflict(new { error.Message }),
            _ => BadRequest(new { error.Message })
        };
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> GetCurrentUser(CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
            return Unauthorized();

        var (isSuccess, value, error) = await _mediator.Send(new GetCurrentUserQuery(Guid.Parse(userId)), ct);

        if (isSuccess)
            return Ok(value);

        return NotFound(new { error!.Message });
    }
}
