using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Application.AssetCategories.Commands;
using SaaS3.Purchasing.Application.AssetCategories.Queries;
using SaaS3.Purchasing.Presentation.DTOs;

namespace SaaS3.Purchasing.Presentation.Controllers;

[ApiController]
[Route("api/purchasing/asset-categories")]
[Authorize]
public class AssetCategoriesController : ControllerBase
{
    private readonly IMediator _mediator;

    public AssetCategoriesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<Result<List<AssetCategoryListItem>>>> GetAll()
    {
        var result = await _mediator.Send(new GetAssetCategoriesQuery());
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<Result<AssetCategoryResponse>>> Create([FromBody] CreateAssetCategoryRequest request)
    {
        var result = await _mediator.Send(new CreateAssetCategoryCommand(request.Name, request.Description));
        return CreatedAtAction(nameof(GetAll), new { }, result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<Result<bool>>> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteAssetCategoryCommand(id));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }
}
