using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.InventoryItems.Queries;

public sealed record GetInventoryItemsQuery(
    string? Search
) : IQuery<Result<List<InventoryItemListItem>>>;

public sealed record InventoryItemListItem(
    Guid Id,
    string Name,
    int Quantity,
    int MinimumStock,
    string Unit,
    string? Location,
    string? CategoryName,
    bool IsLowStock,
    DateTime CreatedAt
);

public sealed class GetInventoryItemsHandler : IRequestHandler<GetInventoryItemsQuery, Result<List<InventoryItemListItem>>>
{
    private readonly PurchasingDbContext _context;

    public GetInventoryItemsHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<List<InventoryItemListItem>>> Handle(GetInventoryItemsQuery request, CancellationToken ct)
    {
        var query = _context.InventoryItems
            .Include(i => i.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
            query = query.Where(i => i.Name.Contains(request.Search));

        var items = await query
            .OrderBy(i => i.Name)
            .Select(i => new InventoryItemListItem(
                i.Id, i.Name, i.Quantity, i.MinimumStock,
                i.Unit, i.Location,
                i.Category != null ? i.Category.Name : null,
                i.Quantity <= i.MinimumStock,
                i.CreatedAt))
            .ToListAsync(ct);

        return Result<List<InventoryItemListItem>>.Success(items);
    }
}
