using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Enums;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.PurchaseRequests.Commands;

public sealed record DeletePurchaseRequestCommand(Guid Id) : ICommand<Result<bool>>;

public sealed class DeletePurchaseRequestHandler : IRequestHandler<DeletePurchaseRequestCommand, Result<bool>>
{
    private readonly PurchasingDbContext _context;

    public DeletePurchaseRequestHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(DeletePurchaseRequestCommand request, CancellationToken ct)
    {
        var purchaseRequest = await _context.PurchaseRequests.FirstOrDefaultAsync(r => r.Id == request.Id, ct);
        if (purchaseRequest is null)
            return Result<bool>.Failure(Error.NotFound("Solicitação não encontrada"));

        if (purchaseRequest.Status != PurchaseRequestStatus.Draft)
            return Result<bool>.Failure(Error.Validation("Apenas solicitações em rascunho podem ser excluídas"));

        _context.PurchaseRequests.Remove(purchaseRequest);
        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
