using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.InventoryItems.Commands;

public sealed record UpdateInventoryItemCommand(
    Guid Id,
    string Name,
    Guid? CategoryId,
    int MinimumStock,
    string? Location,
    string Unit
) : ICommand<Result<bool>>;

public sealed class UpdateInventoryItemValidator : AbstractValidator<UpdateInventoryItemCommand>
{
    public UpdateInventoryItemValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class UpdateInventoryItemHandler : IRequestHandler<UpdateInventoryItemCommand, Result<bool>>
{
    private readonly PurchasingDbContext _context;

    public UpdateInventoryItemHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(UpdateInventoryItemCommand request, CancellationToken ct)
    {
        var item = await _context.InventoryItems.FirstOrDefaultAsync(i => i.Id == request.Id, ct);
        if (item is null)
            return Result<bool>.Failure(Error.NotFound("Item de estoque não encontrado"));

        item.Name = request.Name;
        item.CategoryId = request.CategoryId;
        item.MinimumStock = request.MinimumStock;
        item.Location = request.Location;
        item.Unit = request.Unit;

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
