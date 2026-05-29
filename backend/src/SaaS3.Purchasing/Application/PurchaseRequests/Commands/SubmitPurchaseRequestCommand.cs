using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Entities;
using SaaS3.Purchasing.Domain.Enums;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.PurchaseRequests.Commands;

public sealed record SubmitPurchaseRequestCommand(Guid Id) : ICommand<Result<bool>>;

public sealed class SubmitPurchaseRequestHandler : IRequestHandler<SubmitPurchaseRequestCommand, Result<bool>>
{
    private readonly PurchasingDbContext _context;

    public SubmitPurchaseRequestHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(SubmitPurchaseRequestCommand request, CancellationToken ct)
    {
        var purchaseRequest = await _context.PurchaseRequests
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == request.Id, ct);

        if (purchaseRequest is null)
            return Result<bool>.Failure(Error.NotFound("Solicitação não encontrada"));

        if (purchaseRequest.Status != PurchaseRequestStatus.Draft)
            return Result<bool>.Failure(Error.Validation("Apenas solicitações em rascunho podem ser submetidas"));

        if (purchaseRequest.Items.Count == 0)
            return Result<bool>.Failure(Error.Validation("Adicione pelo menos um item antes de submeter"));

        var rules = await _context.PurchaseApprovalRules
            .Where(r => r.MinAmount <= purchaseRequest.TotalEstimatedValue && r.MaxAmount >= purchaseRequest.TotalEstimatedValue)
            .OrderBy(r => r.Order)
            .ToListAsync(ct);

        // Use ExecuteUpdateAsync to avoid concurrency issues
        await _context.PurchaseRequests
            .Where(r => r.Id == request.Id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(r => r.Status, PurchaseRequestStatus.PendingApproval)
                .SetProperty(r => r.CurrentApprovalLevel, 1)
                .SetProperty(r => r.UpdatedAt, DateTime.UtcNow), ct);

        // Add approval steps
        var steps = new List<PurchaseApprovalStep>();
        if (rules.Count > 0)
        {
            foreach (var rule in rules)
            {
                steps.Add(new PurchaseApprovalStep
                {
                    PurchaseRequestId = request.Id,
                    Level = rule.Order,
                    Order = rule.Order,
                    ApproverUserId = Guid.Empty,
                    Status = ApprovalStepStatus.Pending,
                });
            }
        }
        else
        {
            steps.Add(new PurchaseApprovalStep
            {
                PurchaseRequestId = request.Id,
                Level = 1,
                Order = 1,
                ApproverUserId = Guid.Empty,
                Status = ApprovalStepStatus.Pending,
            });
        }

        _context.PurchaseApprovalSteps.AddRange(steps);
        await _context.SaveChangesAsync(ct);

        return Result<bool>.Success(true);
    }
}
