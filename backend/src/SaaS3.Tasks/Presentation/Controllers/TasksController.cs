using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Tasks.Application.Tasks.Commands;
using SaaS3.Tasks.Application.Tasks.Queries;
using SaaS3.Tasks.Application.Comments.Commands;
using SaaS3.Tasks.Application.Checklist.Commands;
using SaaS3.Tasks.Presentation.DTOs;
using System.Security.Claims;

namespace SaaS3.Tasks.Presentation.Controllers;

[ApiController]
[Route("api/tasks")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly IMediator _mediator;

    public TasksController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<Result<List<TaskListItem>>>> GetAll(
        [FromQuery] string? status, [FromQuery] string? priority,
        [FromQuery] Guid? assignedTo, [FromQuery] string? module,
        [FromQuery] string? search)
    {
        var result = await _mediator.Send(new GetTasksQuery(
            status, priority, assignedTo, module, search));
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Result<TaskDetailResponse>>> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetTaskByIdQuery(id));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<ActionResult<Result<TaskResponse>>> Create([FromBody] CreateTaskRequest request)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _mediator.Send(new CreateTaskCommand(
            request.Title, request.Description, request.Priority,
            request.Module, request.AssignedToId, request.DueDate, userId));
        return CreatedAtAction(nameof(GetById), new { id = result.Value?.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Result<TaskResponse>>> Update(
        Guid id, [FromBody] UpdateTaskRequest request)
    {
        var result = await _mediator.Send(new UpdateTaskCommand(
            id, request.Title, request.Description, request.Priority,
            request.AssignedToId, request.DueDate));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<Result<bool>>> ChangeStatus(
        Guid id, [FromBody] ChangeStatusRequest request)
    {
        var result = await _mediator.Send(new ChangeTaskStatusCommand(id, request.Status));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<Result<bool>>> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteTaskCommand(id));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost("{id:guid}/comments")]
    public async Task<ActionResult<Result<CommentResponse>>> AddComment(
        Guid id, [FromBody] AddCommentRequest request)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _mediator.Send(new AddCommentCommand(id, request.Content, userId));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPut("{id:guid}/checklist")]
    public async Task<ActionResult<Result<bool>>> SaveChecklist(
        Guid id, [FromBody] SaveChecklistRequest request)
    {
        var items = request.Items.Select(i => new ChecklistItemInput(i.Id, i.Title, i.IsCompleted, i.Order)).ToList();
        var result = await _mediator.Send(new SaveChecklistCommand(id, items));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }
}
