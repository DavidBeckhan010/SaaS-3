using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.InventoryMovements.Queries;

public sealed record GetInventoryMovementsQuery(
    Guid? InventoryItemId
) : IQuery<Result<List<InventoryMovementListItem>>>;

public sealed record InventoryMovementListItem(
    Guid Id,
    Guid InventoryItemId,
    string ItemName,
    string Type,
    int Quantity,
    int PreviousQuantity,
    int NewQuantity,
    string? Notes,
    DateTime CreatedAt
);

public sealed class GetInventoryMovementsHandler : IRequestHandler<GetInventoryMovementsQuery, Result<List<InventoryMovementListItem>>>
{
    private readonly PurchasingDbContext _context;

    public GetInventoryMovementsHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<List<InventoryMovementListItem>>> Handle(GetInventoryMovementsQuery request, CancellationToken ct)
    {
        var query = _context.InventoryMovements
            .Include(m => m.InventoryItem)
            .AsQueryable();

        if (request.InventoryItemId.HasValue)
            query = query.Where(m => m.InventoryItemId == request.InventoryItemId.Value);

        var items = await query
            .OrderByDescending(m => m.CreatedAt)
            .Take(100)
            .Select(m => new InventoryMovementListItem(
                m.Id, m.InventoryItemId,
                m.InventoryItem.Name,
                m.Type.ToString(), m.Quantity,
                m.PreviousQuantity, m.NewQuantity,
                m.Notes, m.CreatedAt))
            .ToListAsync(ct);

        return Result<List<InventoryMovementListItem>>.Success(items);
    }
}
