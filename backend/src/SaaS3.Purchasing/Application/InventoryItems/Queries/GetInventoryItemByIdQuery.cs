using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.InventoryItems.Queries;

public sealed record GetInventoryItemByIdQuery(Guid Id) : IQuery<Result<InventoryItemDetailResponse>>;

public sealed record InventoryItemDetailResponse(
    Guid Id,
    string Name,
    Guid? CategoryId,
    string? CategoryName,
    int Quantity,
    int MinimumStock,
    string Unit,
    string? Location,
    bool IsLowStock,
    DateTime CreatedAt
);

public sealed class GetInventoryItemByIdHandler : IRequestHandler<GetInventoryItemByIdQuery, Result<InventoryItemDetailResponse>>
{
    private readonly PurchasingDbContext _context;

    public GetInventoryItemByIdHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<InventoryItemDetailResponse>> Handle(GetInventoryItemByIdQuery request, CancellationToken ct)
    {
        var item = await _context.InventoryItems
            .Include(i => i.Category)
            .FirstOrDefaultAsync(i => i.Id == request.Id, ct);

        if (item is null)
            return Result<InventoryItemDetailResponse>.Failure(Error.NotFound("Item de estoque não encontrado"));

        return Result<InventoryItemDetailResponse>.Success(new InventoryItemDetailResponse(
            item.Id, item.Name,
            item.CategoryId, item.Category?.Name,
            item.Quantity, item.MinimumStock,
            item.Unit, item.Location,
            item.Quantity <= item.MinimumStock,
            item.CreatedAt));
    }
}
