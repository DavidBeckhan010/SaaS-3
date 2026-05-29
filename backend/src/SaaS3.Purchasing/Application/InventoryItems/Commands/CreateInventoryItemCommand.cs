using FluentValidation;
using MediatR;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Entities;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.InventoryItems.Commands;

public sealed record CreateInventoryItemCommand(
    string Name,
    Guid? CategoryId,
    int MinimumStock,
    string? Location,
    string Unit
) : ICommand<Result<InventoryItemResponse>>;

public sealed record InventoryItemResponse(
    Guid Id,
    string Name,
    int Quantity,
    DateTime CreatedAt
);

public sealed class CreateInventoryItemValidator : AbstractValidator<CreateInventoryItemCommand>
{
    public CreateInventoryItemValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Unit).NotEmpty().MaximumLength(20);
        RuleFor(x => x.MinimumStock).GreaterThanOrEqualTo(0);
    }
}

public sealed class CreateInventoryItemHandler : IRequestHandler<CreateInventoryItemCommand, Result<InventoryItemResponse>>
{
    private readonly PurchasingDbContext _context;

    public CreateInventoryItemHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<InventoryItemResponse>> Handle(CreateInventoryItemCommand request, CancellationToken ct)
    {
        var item = new InventoryItem
        {
            Name = request.Name,
            CategoryId = request.CategoryId,
            Quantity = 0,
            MinimumStock = request.MinimumStock,
            Location = request.Location,
            Unit = request.Unit,
        };

        _context.InventoryItems.Add(item);
        await _context.SaveChangesAsync(ct);

        return Result<InventoryItemResponse>.Success(new InventoryItemResponse(
            item.Id, item.Name, item.Quantity, item.CreatedAt));
    }
}
