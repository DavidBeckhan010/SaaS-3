using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Enums;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.Reports.Queries;

public sealed record GetAssetReportQuery() : IQuery<Result<AssetReportResponse>>;

public sealed record AssetReportResponse(
    int TotalAssets,
    int Available,
    int Assigned,
    int InMaintenance,
    int Retired,
    decimal TotalValue,
    decimal AverageValue,
    List<AssetCategoryDistribution> CategoryDistribution
);

public sealed record AssetCategoryDistribution(string Category, int Count, decimal Value);

public sealed class GetAssetReportHandler : IRequestHandler<GetAssetReportQuery, Result<AssetReportResponse>>
{
    private readonly PurchasingDbContext _context;

    public GetAssetReportHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<AssetReportResponse>> Handle(GetAssetReportQuery request, CancellationToken ct)
    {
        var assets = await _context.Assets
            .Include(a => a.Category)
            .ToListAsync(ct);

        var totalAssets = assets.Count;
        var available = assets.Count(a => a.Status == AssetStatus.Available);
        var assigned = assets.Count(a => a.Status == AssetStatus.Assigned);
        var inMaintenance = assets.Count(a => a.Status == AssetStatus.Maintenance);
        var retired = assets.Count(a => a.Status == AssetStatus.Retired);

        var totalValue = assets.Where(a => a.PurchaseValue.HasValue).Sum(a => a.PurchaseValue!.Value);
        var averageValue = assets.Where(a => a.PurchaseValue.HasValue).Any()
            ? assets.Where(a => a.PurchaseValue.HasValue).Average(a => a.PurchaseValue!.Value)
            : 0;

        var categoryDistribution = assets
            .GroupBy(a => a.Category?.Name ?? "Sem Categoria")
            .Select(g => new AssetCategoryDistribution(
                g.Key, g.Count(),
                g.Where(a => a.PurchaseValue.HasValue).Sum(a => a.PurchaseValue!.Value)))
            .OrderBy(d => d.Category)
            .ToList();

        return Result<AssetReportResponse>.Success(new AssetReportResponse(
            totalAssets, available, assigned, inMaintenance, retired,
            totalValue, averageValue, categoryDistribution));
    }
}
