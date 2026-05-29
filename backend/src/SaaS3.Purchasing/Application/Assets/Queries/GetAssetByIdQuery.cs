using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.Assets.Queries;

public sealed record GetAssetByIdQuery(Guid Id) : IQuery<Result<AssetDetailResponse>>;

public sealed record AssetDetailResponse(
    Guid Id,
    string AssetTag,
    string Name,
    Guid? CategoryId,
    string? CategoryName,
    string? SerialNumber,
    DateTime? PurchaseDate,
    decimal? PurchaseValue,
    string Status,
    Guid? AssignedToUserId,
    Guid? DepartmentId,
    string? Location,
    DateTime? AssignedAt,
    DateTime? ReturnedAt,
    DateTime CreatedAt
);

public sealed class GetAssetByIdHandler : IRequestHandler<GetAssetByIdQuery, Result<AssetDetailResponse>>
{
    private readonly PurchasingDbContext _context;

    public GetAssetByIdHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<AssetDetailResponse>> Handle(GetAssetByIdQuery request, CancellationToken ct)
    {
        var asset = await _context.Assets
            .Include(a => a.Category)
            .FirstOrDefaultAsync(a => a.Id == request.Id, ct);

        if (asset is null)
            return Result<AssetDetailResponse>.Failure(Error.NotFound("Ativo não encontrado"));

        return Result<AssetDetailResponse>.Success(new AssetDetailResponse(
            asset.Id, asset.AssetTag, asset.Name,
            asset.CategoryId,
            asset.Category?.Name,
            asset.SerialNumber,
            asset.PurchaseDate,
            asset.PurchaseValue,
            asset.Status.ToString(),
            asset.AssignedToUserId,
            asset.DepartmentId,
            asset.Location,
            asset.AssignedAt,
            asset.ReturnedAt,
            asset.CreatedAt));
    }
}
