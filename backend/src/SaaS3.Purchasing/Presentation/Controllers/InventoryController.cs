using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Application.InventoryItems.Commands;
using SaaS3.Purchasing.Application.InventoryItems.Queries;
using SaaS3.Purchasing.Application.InventoryMovements.Commands;
using SaaS3.Purchasing.Application.InventoryMovements.Queries;
using SaaS3.Purchasing.Domain.Enums;
using SaaS3.Purchasing.Infrastructure;
using SaaS3.Purchasing.Presentation.DTOs;
using System.Security.Claims;

namespace SaaS3.Purchasing.Presentation.Controllers;

[ApiController]
[Route("api/purchasing/inventory")]
[Authorize]
public class InventoryController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ActivityLogger _activityLogger;

    public InventoryController(IMediator mediator, ActivityLogger activityLogger)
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
    public async Task<ActionResult<Result<List<InventoryItemListItem>>>> GetAll([FromQuery] string? search)
    {
        var result = await _mediator.Send(new GetInventoryItemsQuery(search));
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Result<InventoryItemDetailResponse>>> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetInventoryItemByIdQuery(id));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<ActionResult<Result<InventoryItemResponse>>> Create([FromBody] CreateInventoryItemRequest request)
    {
        var result = await _mediator.Send(new CreateInventoryItemCommand(
            request.Name, request.CategoryId, request.MinimumStock, request.Location, request.Unit));

        if (result.IsSuccess)
            await _activityLogger.LogAsync(GetCurrentUserId(), $"Criou item de estoque: {request.Name}", "estoque", "InventoryItem", result.Value!.Id.ToString());

        return CreatedAtAction(nameof(GetById), new { id = result.Value?.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Result<bool>>> Update(Guid id, [FromBody] UpdateInventoryItemRequest request)
    {
        var result = await _mediator.Send(new UpdateInventoryItemCommand(
            id, request.Name, request.CategoryId, request.MinimumStock, request.Location, request.Unit));

        if (result.IsSuccess)
            await _activityLogger.LogAsync(GetCurrentUserId(), "Atualizou item de estoque", "estoque", "InventoryItem", id.ToString());

        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<Result<bool>>> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteInventoryItemCommand(id));

        if (result.IsSuccess)
            await _activityLogger.LogAsync(GetCurrentUserId(), "Excluiu item de estoque", "estoque", "InventoryItem", id.ToString());

        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpGet("movements")]
    public async Task<ActionResult<Result<List<InventoryMovementListItem>>>> GetMovements(
        [FromQuery] Guid? inventoryItemId)
    {
        var result = await _mediator.Send(new GetInventoryMovementsQuery(inventoryItemId));
        return Ok(result);
    }

    [HttpPost("movements")]
    public async Task<ActionResult<Result<InventoryMovementResponse>>> CreateMovement(
        [FromBody] CreateInventoryMovementRequest request)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var type = Enum.Parse<InventoryMovementType>(request.Type, true);

        var result = await _mediator.Send(new CreateInventoryMovementCommand(
            request.InventoryItemId, type, request.Quantity, userId, request.Notes));

        if (result.IsSuccess)
        {
            var typeLabel = request.Type switch
            {
                "Entry" => "Entrada",
                "Output" => "Saída",
                "Transfer" => "Transferência",
                "Adjustment" => "Ajuste",
                _ => request.Type
            };
            await _activityLogger.LogAsync(userId, $"Realizou {typeLabel} de {request.Quantity} unidades no estoque", "estoque", "InventoryMovement", result.Value!.Id.ToString());
        }

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetMovements), new { inventoryItemId = request.InventoryItemId }, result)
            : BadRequest(result);
    }
}
