using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.AssetCategories.Queries;

public sealed record GetAssetCategoriesQuery() : IQuery<Result<List<AssetCategoryListItem>>>;

public sealed record AssetCategoryListItem(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    int AssetCount,
    DateTime CreatedAt
);

public sealed class GetAssetCategoriesHandler : IRequestHandler<GetAssetCategoriesQuery, Result<List<AssetCategoryListItem>>>
{
    private readonly PurchasingDbContext _context;

    public GetAssetCategoriesHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<List<AssetCategoryListItem>>> Handle(GetAssetCategoriesQuery request, CancellationToken ct)
    {
        var items = await _context.AssetCategories
            .Include(c => c.Assets)
            .OrderBy(c => c.Name)
            .Select(c => new AssetCategoryListItem(
                c.Id, c.Name, c.Slug, c.Description,
                c.Assets.Count,
                c.CreatedAt))
            .ToListAsync(ct);

        return Result<List<AssetCategoryListItem>>.Success(items);
    }
}
