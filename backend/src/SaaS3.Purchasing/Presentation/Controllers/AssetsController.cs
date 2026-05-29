using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Application.Assets.Commands;
using SaaS3.Purchasing.Application.Assets.Queries;
using SaaS3.Purchasing.Infrastructure;
using SaaS3.Purchasing.Presentation.DTOs;
using System.Security.Claims;

namespace SaaS3.Purchasing.Presentation.Controllers;

[ApiController]
[Route("api/purchasing/assets")]
[Authorize]
public class AssetsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ActivityLogger _activityLogger;

    public AssetsController(IMediator mediator, ActivityLogger activityLogger)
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
    public async Task<ActionResult<Result<List<AssetListItem>>>> GetAll(
        [FromQuery] string? status, [FromQuery] Guid? categoryId, [FromQuery] string? search)
    {
        var result = await _mediator.Send(new GetAssetsQuery(status, categoryId, search));
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Result<AssetDetailResponse>>> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetAssetByIdQuery(id));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<ActionResult<Result<AssetResponse>>> Create([FromBody] CreateAssetRequest request)
    {
        var result = await _mediator.Send(new CreateAssetCommand(
            request.Name, request.CategoryId, request.SerialNumber,
            request.PurchaseDate, request.PurchaseValue,
            request.DepartmentId, request.Location));

        if (result.IsSuccess)
            await _activityLogger.LogAsync(GetCurrentUserId(), $"Criou ativo {result.Value!.AssetTag}", "patrimonio", "Asset", result.Value!.Id.ToString());

        return CreatedAtAction(nameof(GetById), new { id = result.Value?.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Result<bool>>> Update(Guid id, [FromBody] UpdateAssetRequest request)
    {
        var result = await _mediator.Send(new UpdateAssetCommand(
            id, request.Name, request.CategoryId, request.SerialNumber,
            request.PurchaseDate, request.PurchaseValue,
            request.DepartmentId, request.Location));

        if (result.IsSuccess)
            await _activityLogger.LogAsync(GetCurrentUserId(), "Atualizou dados de ativo", "patrimonio", "Asset", id.ToString());

        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost("{id:guid}/assign")]
    public async Task<ActionResult<Result<bool>>> Assign(Guid id, [FromBody] AssignAssetRequest request)
    {
        var result = await _mediator.Send(new AssignAssetCommand(id, request.AssignedToUserId, request.DepartmentId));

        if (result.IsSuccess)
            await _activityLogger.LogAsync(GetCurrentUserId(), "Atribuiu ativo a usuário", "patrimonio", "Asset", id.ToString());

        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("{id:guid}/return")]
    public async Task<ActionResult<Result<bool>>> Return(Guid id)
    {
        var result = await _mediator.Send(new ReturnAssetCommand(id));

        if (result.IsSuccess)
            await _activityLogger.LogAsync(GetCurrentUserId(), "Devolceu ativo", "patrimonio", "Asset", id.ToString());

        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<Result<bool>>> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteAssetCommand(id));

        if (result.IsSuccess)
            await _activityLogger.LogAsync(GetCurrentUserId(), "Excluiu ativo", "patrimonio", "Asset", id.ToString());

        return result.IsSuccess ? Ok(result) : NotFound(result);
    }
}
