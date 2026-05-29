using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Application.PurchaseRequests.Commands;
using SaaS3.Purchasing.Application.PurchaseRequests.Queries;
using SaaS3.Purchasing.Infrastructure;
using SaaS3.Purchasing.Presentation.DTOs;
using System.Security.Claims;

namespace SaaS3.Purchasing.Presentation.Controllers;

[ApiController]
[Route("api/purchasing/requests")]
[Authorize]
public class PurchaseRequestsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ActivityLogger _activityLogger;

    public PurchaseRequestsController(IMediator mediator, ActivityLogger activityLogger)
    {
        _mediator = mediator;
        _activityLogger = activityLogger;
    }

    private Guid? GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(userId, out var id) ? id : null;
    }

    [HttpGet]
    public async Task<ActionResult<Result<List<PurchaseRequestListItem>>>> GetAll(
        [FromQuery] string? status, [FromQuery] Guid? departmentId, [FromQuery] string? search)
    {
        var result = await _mediator.Send(new GetPurchaseRequestsQuery(status, departmentId, search));
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Result<PurchaseRequestDetailResponse>>> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetPurchaseRequestByIdQuery(id));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<ActionResult<Result<PurchaseRequestResponse>>> Create([FromBody] CreatePurchaseRequestRequest request)
    {
        var priority = Enum.Parse<SaaS3.Purchasing.Domain.Enums.PurchasePriority>(request.Priority, true);
        var items = request.Items.Select(i => new CreatePurchaseRequestItemCommand(
            i.ProductName, i.Quantity, i.Unit, i.EstimatedPrice, i.CategoryId, i.Notes)).ToList();

        var result = await _mediator.Send(new CreatePurchaseRequestCommand(
            request.Title, request.Description, priority,
            request.DepartmentId, request.RequestedByUserId,
            request.Justification, request.NeededByDate, items));

        if (result.IsSuccess)
            await _activityLogger.LogAsync(GetCurrentUserId(), "Criou solicitação de compra", "compras", "PurchaseRequest", result.Value!.Id.ToString());

        return CreatedAtAction(nameof(GetById), new { id = result.Value?.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Result<bool>>> Update(Guid id, [FromBody] UpdatePurchaseRequestRequest request)
    {
        var priority = Enum.Parse<SaaS3.Purchasing.Domain.Enums.PurchasePriority>(request.Priority, true);
        var result = await _mediator.Send(new UpdatePurchaseRequestCommand(
            id, request.Title, request.Description, priority,
            request.Justification, request.NeededByDate));

        if (result.IsSuccess)
            await _activityLogger.LogAsync(GetCurrentUserId(), "Atualizou solicitação de compra", "compras", "PurchaseRequest", id.ToString());

        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost("{id:guid}/submit")]
    public async Task<ActionResult<Result<bool>>> Submit(Guid id)
    {
        var result = await _mediator.Send(new SubmitPurchaseRequestCommand(id));

        if (result.IsSuccess)
            await _activityLogger.LogAsync(GetCurrentUserId(), "Submeteu solicitação para aprovação", "compras", "PurchaseRequest", id.ToString());

        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("{id:guid}/approve")]
    public async Task<ActionResult<Result<bool>>> Approve(Guid id, [FromBody] ApproveRequest request)
    {
        var result = await _mediator.Send(new ApprovePurchaseRequestCommand(id, request.ApproverUserId, request.Comments));

        if (result.IsSuccess)
            await _activityLogger.LogAsync(request.ApproverUserId, "Aprovou solicitação de compra", "compras", "PurchaseRequest", id.ToString());

        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("{id:guid}/reject")]
    public async Task<ActionResult<Result<bool>>> Reject(Guid id, [FromBody] RejectRequest request)
    {
        var result = await _mediator.Send(new RejectPurchaseRequestCommand(id, request.ApproverUserId, request.Reason));

        if (result.IsSuccess)
            await _activityLogger.LogAsync(request.ApproverUserId, "Rejeitou solicitação de compra", "compras", "PurchaseRequest", id.ToString());

        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<Result<bool>>> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeletePurchaseRequestCommand(id));

        if (result.IsSuccess)
            await _activityLogger.LogAsync(GetCurrentUserId(), "Excluiu solicitação de compra", "compras", "PurchaseRequest", id.ToString());

        return result.IsSuccess ? Ok(result) : NotFound(result);
    }
}
