using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Enums;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.PurchaseRequests.Commands;

public sealed record UpdatePurchaseRequestCommand(
    Guid Id,
    string Title,
    string? Description,
    PurchasePriority Priority,
    string? Justification,
    DateTime? NeededByDate
) : ICommand<Result<bool>>;

public sealed class UpdatePurchaseRequestValidator : AbstractValidator<UpdatePurchaseRequestCommand>
{
    public UpdatePurchaseRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
    }
}

public sealed class UpdatePurchaseRequestHandler : IRequestHandler<UpdatePurchaseRequestCommand, Result<bool>>
{
    private readonly PurchasingDbContext _context;

    public UpdatePurchaseRequestHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(UpdatePurchaseRequestCommand request, CancellationToken ct)
    {
        var purchaseRequest = await _context.PurchaseRequests.FirstOrDefaultAsync(r => r.Id == request.Id, ct);
        if (purchaseRequest is null)
            return Result<bool>.Failure(Error.NotFound("Solicitação não encontrada"));

        if (purchaseRequest.Status != PurchaseRequestStatus.Draft)
            return Result<bool>.Failure(Error.Validation("Apenas solicitações em rascunho podem ser editadas"));

        purchaseRequest.Title = request.Title;
        purchaseRequest.Description = request.Description;
        purchaseRequest.Priority = request.Priority;
        purchaseRequest.Justification = request.Justification;
        purchaseRequest.NeededByDate = request.NeededByDate;

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
