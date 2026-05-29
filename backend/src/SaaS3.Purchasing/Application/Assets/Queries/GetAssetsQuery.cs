using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Enums;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.Assets.Queries;

public sealed record GetAssetsQuery(
    string? Status,
    Guid? CategoryId,
    string? Search
) : IQuery<Result<List<AssetListItem>>>;

public sealed record AssetListItem(
    Guid Id,
    string AssetTag,
    string Name,
    string Status,
    string? CategoryName,
    string? AssignedToName,
    string? Location,
    DateTime CreatedAt
);

public sealed class GetAssetsHandler : IRequestHandler<GetAssetsQuery, Result<List<AssetListItem>>>
{
    private readonly PurchasingDbContext _context;

    public GetAssetsHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<List<AssetListItem>>> Handle(GetAssetsQuery request, CancellationToken ct)
    {
        var query = _context.Assets
            .Include(a => a.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Status) && Enum.TryParse<AssetStatus>(request.Status, true, out var status))
            query = query.Where(a => a.Status == status);

        if (request.CategoryId.HasValue)
            query = query.Where(a => a.CategoryId == request.CategoryId.Value);

        if (!string.IsNullOrWhiteSpace(request.Search))
            query = query.Where(a => a.Name.Contains(request.Search) || a.AssetTag.Contains(request.Search));

        var items = await query
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new AssetListItem(
                a.Id, a.AssetTag, a.Name,
                a.Status.ToString(),
                a.Category != null ? a.Category.Name : null,
                null,
                a.Location,
                a.CreatedAt))
            .ToListAsync(ct);

        return Result<List<AssetListItem>>.Success(items);
    }
}
