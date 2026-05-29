using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.PurchaseRequests.Queries;

public sealed record GetPurchaseRequestByIdQuery(Guid Id) : IQuery<Result<PurchaseRequestDetailResponse>>;

public sealed record PurchaseRequestDetailResponse(
    Guid Id,
    string RequestNumber,
    string Title,
    string? Description,
    Guid RequestedByUserId,
    Guid DepartmentId,
    string Status,
    string Priority,
    decimal TotalEstimatedValue,
    string? Justification,
    DateTime? NeededByDate,
    int CurrentApprovalLevel,
    string? RejectedReason,
    DateTime? CompletedAt,
    List<PurchaseRequestItemResponse> Items,
    List<PurchaseApprovalStepResponse> ApprovalSteps,
    DateTime CreatedAt
);

public sealed record PurchaseRequestItemResponse(
    Guid Id,
    string ProductName,
    int Quantity,
    string Unit,
    decimal EstimatedPrice,
    Guid? CategoryId,
    string? Notes
);

public sealed record PurchaseApprovalStepResponse(
    Guid Id,
    int Level,
    int Order,
    Guid ApproverUserId,
    string Status,
    string? Comments,
    DateTime? ApprovedAt
);

public sealed class GetPurchaseRequestByIdHandler : IRequestHandler<GetPurchaseRequestByIdQuery, Result<PurchaseRequestDetailResponse>>
{
    private readonly PurchasingDbContext _context;

    public GetPurchaseRequestByIdHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<PurchaseRequestDetailResponse>> Handle(GetPurchaseRequestByIdQuery request, CancellationToken ct)
    {
        var purchaseRequest = await _context.PurchaseRequests
            .Include(r => r.Items)
            .Include(r => r.ApprovalSteps)
            .FirstOrDefaultAsync(r => r.Id == request.Id, ct);

        if (purchaseRequest is null)
            return Result<PurchaseRequestDetailResponse>.Failure(Error.NotFound("Solicitação não encontrada"));

        return Result<PurchaseRequestDetailResponse>.Success(new PurchaseRequestDetailResponse(
            purchaseRequest.Id,
            purchaseRequest.RequestNumber,
            purchaseRequest.Title,
            purchaseRequest.Description,
            purchaseRequest.RequestedByUserId,
            purchaseRequest.DepartmentId,
            purchaseRequest.Status.ToString(),
            purchaseRequest.Priority.ToString(),
            purchaseRequest.TotalEstimatedValue,
            purchaseRequest.Justification,
            purchaseRequest.NeededByDate,
            purchaseRequest.CurrentApprovalLevel,
            purchaseRequest.RejectedReason,
            purchaseRequest.CompletedAt,
            purchaseRequest.Items.Select(i => new PurchaseRequestItemResponse(
                i.Id, i.ProductName, i.Quantity, i.Unit, i.EstimatedPrice, i.CategoryId, i.Notes)).ToList(),
            purchaseRequest.ApprovalSteps.Select(s => new PurchaseApprovalStepResponse(
                s.Id, s.Level, s.Order, s.ApproverUserId,
                s.Status.ToString(), s.Comments, s.ApprovedAt)).ToList(),
            purchaseRequest.CreatedAt));
    }
}
