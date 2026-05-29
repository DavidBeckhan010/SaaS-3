using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Workflows.Application.Workflows.Commands;
using SaaS3.Workflows.Application.Workflows.Queries;
using SaaS3.Workflows.Application.Executions.Commands;
using SaaS3.Workflows.Application.Executions.Queries;
using SaaS3.Workflows.Presentation.DTOs;

namespace SaaS3.Workflows.Presentation.Controllers;

[ApiController]
[Route("api/workflows")]
[Authorize]
public class WorkflowsController : ControllerBase
{
    private readonly IMediator _mediator;

    public WorkflowsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<Result<List<WorkflowListItem>>>> GetAll([FromQuery] string? module)
    {
        var result = await _mediator.Send(new GetWorkflowsQuery(module));
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Result<WorkflowDetailResponse>>> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetWorkflowByIdQuery(id));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<ActionResult<Result<WorkflowResponse>>> Create([FromBody] CreateWorkflowRequest request)
    {
        var result = await _mediator.Send(new CreateWorkflowCommand(
            request.Name, request.Description, request.Module,
            request.SlaExpectedMinutes, request.SlaWarningMinutes));
        return CreatedAtAction(nameof(GetById), new { id = result.Value?.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Result<WorkflowResponse>>> Update(Guid id, [FromBody] UpdateWorkflowRequest request)
    {
        var result = await _mediator.Send(new UpdateWorkflowCommand(
            id, request.Name, request.Description,
            request.SlaExpectedMinutes, request.SlaWarningMinutes));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<Result<bool>>> ChangeStatus(Guid id, [FromBody] ChangeStatusRequest request)
    {
        var result = await _mediator.Send(new ChangeWorkflowStatusCommand(id, request.Status));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<Result<bool>>> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteWorkflowCommand(id));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPut("{id:guid}/diagram")]
    public async Task<ActionResult<Result<bool>>> SaveDiagram(Guid id, [FromBody] SaveDiagramRequest request)
    {
        var nodes = request.Nodes.Select(n => new DiagramNodeItem(
            n.Id, n.Label, n.Type, n.PositionX, n.PositionY, n.Config)).ToList();
        var edges = request.Edges.Select(e => new DiagramEdgeItem(
            e.Id, e.SourceNodeId, e.TargetNodeId, e.Label, e.Condition)).ToList();

        var result = await _mediator.Send(new SaveDiagramCommand(id, nodes, edges));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost("{id:guid}/trigger")]
    public async Task<ActionResult<Result<Guid>>> Trigger(Guid id, [FromBody] TriggerWorkflowRequest request)
    {
        var result = await _mediator.Send(new TriggerWorkflowCommand(id, request.TriggeredById, request.TriggeredByType));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("{id:guid}/executions")]
    public async Task<ActionResult<Result<List<ExecutionItem>>>> GetExecutions(Guid id)
    {
        var result = await _mediator.Send(new GetExecutionsQuery(id));
        return Ok(result);
    }

    [HttpGet("analytics")]
    public async Task<ActionResult<Result<WorkflowAnalyticsResponse>>> GetAnalytics([FromQuery] string? module)
    {
        var result = await _mediator.Send(new GetWorkflowAnalyticsQuery(module));
        return Ok(result);
    }

    [HttpGet("{id:guid}/analytics")]
    public async Task<ActionResult<Result<WorkflowAnalyticsByIdResponse>>> GetAnalyticsById(Guid id)
    {
        var result = await _mediator.Send(new GetWorkflowAnalyticsByIdQuery(id));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }
}
