using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Enums;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.PurchaseRequests.Commands;

public sealed record ApprovePurchaseRequestCommand(
    Guid Id,
    Guid ApproverUserId,
    string? Comments
) : ICommand<Result<bool>>;

public sealed class ApprovePurchaseRequestHandler : IRequestHandler<ApprovePurchaseRequestCommand, Result<bool>>
{
    private readonly PurchasingDbContext _context;

    public ApprovePurchaseRequestHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(ApprovePurchaseRequestCommand request, CancellationToken ct)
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

        currentStep.Status = ApprovalStepStatus.Approved;
        currentStep.Comments = request.Comments;
        currentStep.ApprovedAt = DateTime.UtcNow;
        currentStep.ApproverUserId = request.ApproverUserId;

        var allApproved = purchaseRequest.ApprovalSteps.All(s => s.Status == ApprovalStepStatus.Approved);

        if (allApproved)
        {
            purchaseRequest.Status = PurchaseRequestStatus.Approved;
            purchaseRequest.CompletedAt = DateTime.UtcNow;
        }
        else
        {
            var nextStep = purchaseRequest.ApprovalSteps
                .Where(s => s.Status == ApprovalStepStatus.Pending)
                .OrderBy(s => s.Order)
                .FirstOrDefault();
            if (nextStep is not null)
                purchaseRequest.CurrentApprovalLevel = nextStep.Level;
        }

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
