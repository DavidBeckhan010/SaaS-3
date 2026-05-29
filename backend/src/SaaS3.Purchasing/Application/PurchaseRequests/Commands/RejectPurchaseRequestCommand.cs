using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Enums;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.PurchaseRequests.Commands;

public sealed record RejectPurchaseRequestCommand(
    Guid Id,
    Guid ApproverUserId,
    string Reason
) : ICommand<Result<bool>>;

public sealed class RejectPurchaseRequestHandler : IRequestHandler<RejectPurchaseRequestCommand, Result<bool>>
{
    private readonly PurchasingDbContext _context;

    public RejectPurchaseRequestHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(RejectPurchaseRequestCommand request, CancellationToken ct)
    {
        var purchaseRequest = await _context.PurchaseRequests
            .Include(r => r.ApprovalSteps)
            .FirstOrDefaultAsync(r => r.Id == request.Id, ct);

        if (purchaseRequest is null)
            return Result<bool>.Failure(Error.NotFound("Solicitação não encontrada"));

        if (purchaseRequest.Status != PurchaseRequestStatus.PendingApproval)
            return Result<bool>.Failure(Error.Validation("Solicitação não está pendente de aprovação"));

        var currentStep = purchaseRequest.ApprovalSteps
            .Where(s => s.Status == ApprovalStepStatus.Pending)
            .OrderBy(s => s.Order)
            .FirstOrDefault();

        if (currentStep is null)
            return Result<bool>.Failure(Error.Validation("Nenhum passo pendente encontrado"));

        currentStep.Status = ApprovalStepStatus.Rejected;
        currentStep.Comments = request.Reason;
        currentStep.ApprovedAt = DateTime.UtcNow;
        currentStep.ApproverUserId = request.ApproverUserId;

        purchaseRequest.Status = PurchaseRequestStatus.Rejected;
        purchaseRequest.RejectedReason = request.Reason;
        purchaseRequest.CompletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
