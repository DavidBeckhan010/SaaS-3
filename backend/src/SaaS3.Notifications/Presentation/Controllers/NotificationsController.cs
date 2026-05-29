using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Notifications.Application.Commands;
using SaaS3.Notifications.Application.Queries;
using SaaS3.Notifications.Presentation.DTOs;
using System.Security.Claims;

namespace SaaS3.Notifications.Presentation.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public NotificationsController(IMediator mediator) => _mediator = mediator;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<Result<List<NotificationItem>>>> GetAll(
        [FromQuery] bool? unreadOnly, [FromQuery] int take = 20)
    {
        var result = await _mediator.Send(new GetNotificationsQuery(UserId, unreadOnly, take));
        return Ok(result);
    }

    [HttpGet("unread-count")]
    public async Task<ActionResult<Result<int>>> GetUnreadCount()
    {
        var result = await _mediator.Send(new GetUnreadCountQuery(UserId));
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<Result<Guid>>> SendToSelf([FromBody] SendNotificationRequest request)
    {
        var result = await _mediator.Send(new SendNotificationCommand(
            UserId, request.Title, request.Message, request.Type,
            request.Module, request.ActionUrl));
        return Ok(result);
    }

    [HttpPost("{id:guid}/read")]
    public async Task<ActionResult<Result<bool>>> MarkAsRead(Guid id)
    {
        var result = await _mediator.Send(new MarkAsReadCommand(id, UserId));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost("read-all")]
    public async Task<ActionResult<Result<bool>>> MarkAllAsRead()
    {
        var result = await _mediator.Send(new MarkAllAsReadCommand(UserId));
        return Ok(result);
    }
}
