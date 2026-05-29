using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Entities;
using SaaS3.Purchasing.Domain.Enums;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.InventoryMovements.Commands;

public sealed record CreateInventoryMovementCommand(
    Guid InventoryItemId,
    InventoryMovementType Type,
    int Quantity,
    Guid UserId,
    string? Notes
) : ICommand<Result<InventoryMovementResponse>>;

public sealed record InventoryMovementResponse(
    Guid Id,
    Guid InventoryItemId,
    string Type,
    int Quantity,
    int PreviousQuantity,
    int NewQuantity,
    DateTime CreatedAt
);

public sealed class CreateInventoryMovementValidator : AbstractValidator<CreateInventoryMovementCommand>
{
    public CreateInventoryMovementValidator()
    {
        RuleFor(x => x.InventoryItemId).NotEmpty();
        RuleFor(x => x.Quantity).GreaterThan(0);
        RuleFor(x => x.UserId).NotEmpty();
    }
}

public sealed class CreateInventoryMovementHandler : IRequestHandler<CreateInventoryMovementCommand, Result<InventoryMovementResponse>>
{
    private readonly PurchasingDbContext _context;

    public CreateInventoryMovementHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<InventoryMovementResponse>> Handle(CreateInventoryMovementCommand request, CancellationToken ct)
    {
        var item = await _context.InventoryItems.FirstOrDefaultAsync(i => i.Id == request.InventoryItemId, ct);
        if (item is null)
            return Result<InventoryMovementResponse>.Failure(Error.NotFound("Item de estoque não encontrado"));

        var previousQuantity = item.Quantity;
        int newQuantity;

        switch (request.Type)
        {
            case InventoryMovementType.Entry:
            case InventoryMovementType.Adjustment:
                newQuantity = previousQuantity + request.Quantity;
                break;
            case InventoryMovementType.Output:
                if (previousQuantity < request.Quantity)
                    return Result<InventoryMovementResponse>.Failure(Error.Validation(
                        $"Estoque insuficiente. Disponível: {previousQuantity}, Solicitado: {request.Quantity}"));
                newQuantity = previousQuantity - request.Quantity;
                break;
            case InventoryMovementType.Transfer:
                if (previousQuantity < request.Quantity)
                    return Result<InventoryMovementResponse>.Failure(Error.Validation(
                        $"Estoque insuficiente para transferência. Disponível: {previousQuantity}, Solicitado: {request.Quantity}"));
                newQuantity = previousQuantity - request.Quantity;
                break;
            default:
                return Result<InventoryMovementResponse>.Failure(Error.Validation("Tipo de movimentação inválido"));
        }

        item.Quantity = newQuantity;

        var movement = new InventoryMovement
        {
            InventoryItemId = request.InventoryItemId,
            Type = request.Type,
            Quantity = request.Quantity,
            PreviousQuantity = previousQuantity,
            NewQuantity = newQuantity,
            UserId = request.UserId,
            Notes = request.Notes,
        };

        _context.InventoryMovements.Add(movement);
        await _context.SaveChangesAsync(ct);

        return Result<InventoryMovementResponse>.Success(new InventoryMovementResponse(
            movement.Id, movement.InventoryItemId,
            movement.Type.ToString(), movement.Quantity,
            movement.PreviousQuantity, movement.NewQuantity,
            movement.CreatedAt));
    }
}
