using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Enums;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.Reports.Queries;

public sealed record GetInventoryReportQuery() : IQuery<Result<InventoryReportResponse>>;

public sealed record InventoryReportResponse(
    int TotalItems,
    int LowStockItems,
    int TotalQuantity,
    int TotalMovements,
    List<LowStockItem> LowStockItemsList,
    List<MovementTypeDistribution> MovementTypeDistribution
);

public sealed record LowStockItem(string Name, int Quantity, int MinimumStock, string Unit);
public sealed record MovementTypeDistribution(string Type, int Count, int TotalQuantity);

public sealed class GetInventoryReportHandler : IRequestHandler<GetInventoryReportQuery, Result<InventoryReportResponse>>
{
    private readonly PurchasingDbContext _context;

    public GetInventoryReportHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<InventoryReportResponse>> Handle(GetInventoryReportQuery request, CancellationToken ct)
    {
        var items = await _context.InventoryItems.ToListAsync(ct);
        var movements = await _context.InventoryMovements.ToListAsync(ct);

        var totalItems = items.Count;
        var lowStockItems = items.Where(i => i.Quantity <= i.MinimumStock).ToList();
        var totalQuantity = items.Sum(i => i.Quantity);
        var totalMovements = movements.Count;

        var lowStockItemsList = lowStockItems
            .Select(i => new LowStockItem(i.Name, i.Quantity, i.MinimumStock, i.Unit))
            .ToList();

        var movementTypeDistribution = movements
            .GroupBy(m => m.Type.ToString())
            .Select(g => new MovementTypeDistribution(
                g.Key, g.Count(), g.Sum(m => m.Quantity)))
            .OrderBy(d => d.Type)
            .ToList();

        return Result<InventoryReportResponse>.Success(new InventoryReportResponse(
            totalItems, lowStockItems.Count, totalQuantity, totalMovements,
            lowStockItemsList, movementTypeDistribution));
    }
}
