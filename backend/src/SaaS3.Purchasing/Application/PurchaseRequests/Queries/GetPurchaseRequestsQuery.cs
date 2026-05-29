using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Enums;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.PurchaseRequests.Queries;

public sealed record GetPurchaseRequestsQuery(
    string? Status,
    Guid? DepartmentId,
    string? Search
) : IQuery<Result<List<PurchaseRequestListItem>>>;

public sealed record PurchaseRequestListItem(
    Guid Id,
    string RequestNumber,
    string Title,
    string Status,
    string Priority,
    decimal TotalEstimatedValue,
    int ItemCount,
    int CurrentApprovalLevel,
    DateTime CreatedAt
);

public sealed class GetPurchaseRequestsHandler : IRequestHandler<GetPurchaseRequestsQuery, Result<List<PurchaseRequestListItem>>>
{
    private readonly PurchasingDbContext _context;

    public GetPurchaseRequestsHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<List<PurchaseRequestListItem>>> Handle(GetPurchaseRequestsQuery request, CancellationToken ct)
    {
        var query = _context.PurchaseRequests
            .Include(r => r.Items)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Status) && Enum.TryParse<PurchaseRequestStatus>(request.Status, true, out var status))
            query = query.Where(r => r.Status == status);

        if (request.DepartmentId.HasValue)
            query = query.Where(r => r.DepartmentId == request.DepartmentId.Value);

        if (!string.IsNullOrWhiteSpace(request.Search))
            query = query.Where(r => r.Title.Contains(request.Search) || r.RequestNumber.Contains(request.Search));

        var items = await query
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new PurchaseRequestListItem(
                r.Id, r.RequestNumber, r.Title,
                r.Status.ToString(), r.Priority.ToString(),
                r.TotalEstimatedValue, r.Items.Count,
                r.CurrentApprovalLevel, r.CreatedAt))
            .ToListAsync(ct);

        return Result<List<PurchaseRequestListItem>>.Success(items);
    }
}
