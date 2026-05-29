using FluentValidation;
using MediatR;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Enums;
using SaaS3.Purchasing.Infrastructure;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.Assets.Commands;

public sealed record CreateAssetCommand(
    string Name,
    Guid? CategoryId,
    string? SerialNumber,
    DateTime? PurchaseDate,
    decimal? PurchaseValue,
    Guid? DepartmentId,
    string? Location
) : ICommand<Result<AssetResponse>>;

public sealed record AssetResponse(
    Guid Id,
    string AssetTag,
    string Name,
    string Status,
    DateTime CreatedAt
);

public sealed class CreateAssetValidator : AbstractValidator<CreateAssetCommand>
{
    public CreateAssetValidator() => RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
}

public sealed class CreateAssetHandler : IRequestHandler<CreateAssetCommand, Result<AssetResponse>>
{
    private readonly PurchasingDbContext _context;
    private readonly AssetTagGenerator _tagGenerator;

    public CreateAssetHandler(PurchasingDbContext context, AssetTagGenerator tagGenerator)
    {
        _context = context;
        _tagGenerator = tagGenerator;
    }

    public async Task<Result<AssetResponse>> Handle(CreateAssetCommand request, CancellationToken ct)
    {
        var assetTag = await _tagGenerator.GenerateAsync(ct);

        var purchaseDate = request.PurchaseDate.HasValue
            ? DateTime.SpecifyKind(request.PurchaseDate.Value, DateTimeKind.Utc)
            : (DateTime?)null;

        var asset = new Domain.Entities.Asset
        {
            AssetTag = assetTag,
            Name = request.Name,
            CategoryId = request.CategoryId,
            SerialNumber = request.SerialNumber,
            PurchaseDate = purchaseDate,
            PurchaseValue = request.PurchaseValue,
            Status = AssetStatus.Available,
            DepartmentId = request.DepartmentId,
            Location = request.Location,
        };

        _context.Assets.Add(asset);
        await _context.SaveChangesAsync(ct);

        return Result<AssetResponse>.Success(new AssetResponse(
            asset.Id, asset.AssetTag, asset.Name,
            asset.Status.ToString(), asset.CreatedAt));
    }
}
