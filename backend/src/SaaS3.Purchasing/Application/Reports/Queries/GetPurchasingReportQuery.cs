using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Enums;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.Reports.Queries;

public sealed record GetPurchasingReportQuery() : IQuery<Result<PurchasingReportResponse>>;

public sealed record PurchasingReportResponse(
    int TotalRequests,
    int PendingApproval,
    int Approved,
    int Rejected,
    int InProgress,
    decimal TotalApprovedValue,
    decimal AverageRequestValue,
    List<MonthlyPurchaseTrend> MonthlyTrend,
    List<PriorityDistribution> PriorityDistribution
);

public sealed record MonthlyPurchaseTrend(string Month, int Count, decimal Value);
public sealed record PriorityDistribution(string Priority, int Count);

public sealed class GetPurchasingReportHandler : IRequestHandler<GetPurchasingReportQuery, Result<PurchasingReportResponse>>
{
    private readonly PurchasingDbContext _context;

    public GetPurchasingReportHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<PurchasingReportResponse>> Handle(GetPurchasingReportQuery request, CancellationToken ct)
    {
        var requests = await _context.PurchaseRequests.ToListAsync(ct);

        var totalRequests = requests.Count;
        var pendingApproval = requests.Count(r => r.Status == PurchaseRequestStatus.PendingApproval);
        var approved = requests.Count(r => r.Status == PurchaseRequestStatus.Approved);
        var rejected = requests.Count(r => r.Status == PurchaseRequestStatus.Rejected);
        var inProgress = requests.Count(r => r.Status == PurchaseRequestStatus.InProgress);

        var approvedRequests = requests.Where(r => r.Status == PurchaseRequestStatus.Approved).ToList();
        var totalApprovedValue = approvedRequests.Sum(r => r.TotalEstimatedValue);
        var averageRequestValue = totalRequests > 0 ? requests.Average(r => r.TotalEstimatedValue) : 0;

        var monthlyTrend = requests
            .GroupBy(r => r.CreatedAt.ToString("yyyy-MM"))
            .Select(g => new MonthlyPurchaseTrend(
                g.Key, g.Count(), g.Sum(r => r.TotalEstimatedValue)))
            .OrderBy(t => t.Month)
            .Take(12)
            .ToList();

        var priorityDistribution = requests
            .GroupBy(r => r.Priority.ToString())
            .Select(g => new PriorityDistribution(g.Key, g.Count()))
            .OrderBy(d => d.Priority)
            .ToList();

        return Result<PurchasingReportResponse>.Success(new PurchasingReportResponse(
            totalRequests, pendingApproval, approved, rejected, inProgress,
            totalApprovedValue, averageRequestValue,
            monthlyTrend, priorityDistribution));
    }
}
