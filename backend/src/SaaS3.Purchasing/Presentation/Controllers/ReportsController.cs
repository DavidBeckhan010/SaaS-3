using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Application.Reports.Queries;

namespace SaaS3.Purchasing.Presentation.Controllers;

[ApiController]
[Route("api/purchasing/reports")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReportsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("purchasing")]
    public async Task<ActionResult<Result<PurchasingReportResponse>>> GetPurchasingReport()
    {
        var result = await _mediator.Send(new GetPurchasingReportQuery());
        return Ok(result);
    }

    [HttpGet("assets")]
    public async Task<ActionResult<Result<AssetReportResponse>>> GetAssetReport()
    {
        var result = await _mediator.Send(new GetAssetReportQuery());
        return Ok(result);
    }

    [HttpGet("inventory")]
    public async Task<ActionResult<Result<InventoryReportResponse>>> GetInventoryReport()
    {
        var result = await _mediator.Send(new GetInventoryReportQuery());
        return Ok(result);
    }
}
