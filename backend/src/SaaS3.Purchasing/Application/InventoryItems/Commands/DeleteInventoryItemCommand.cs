using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.InventoryItems.Commands;

public sealed record DeleteInventoryItemCommand(Guid Id) : ICommand<Result<bool>>;

public sealed class DeleteInventoryItemHandler : IRequestHandler<DeleteInventoryItemCommand, Result<bool>>
{
    private readonly PurchasingDbContext _context;

    public DeleteInventoryItemHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(DeleteInventoryItemCommand request, CancellationToken ct)
    {
        var item = await _context.InventoryItems.FirstOrDefaultAsync(i => i.Id == request.Id, ct);
        if (item is null)
            return Result<bool>.Failure(Error.NotFound("Item de estoque não encontrado"));

        _context.InventoryItems.Remove(item);
        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
