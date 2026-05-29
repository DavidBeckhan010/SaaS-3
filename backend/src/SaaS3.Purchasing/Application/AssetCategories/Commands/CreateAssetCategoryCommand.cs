using FluentValidation;
using MediatR;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Entities;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.AssetCategories.Commands;

public sealed record CreateAssetCategoryCommand(
    string Name,
    string? Description
) : ICommand<Result<AssetCategoryResponse>>;

public sealed record AssetCategoryResponse(
    Guid Id,
    string Name,
    string Slug,
    DateTime CreatedAt
);

public sealed class CreateAssetCategoryValidator : AbstractValidator<CreateAssetCategoryCommand>
{
    public CreateAssetCategoryValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
    }
}

public sealed class CreateAssetCategoryHandler : IRequestHandler<CreateAssetCategoryCommand, Result<AssetCategoryResponse>>
{
    private readonly PurchasingDbContext _context;

    public CreateAssetCategoryHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<AssetCategoryResponse>> Handle(CreateAssetCategoryCommand request, CancellationToken ct)
    {
        var slug = request.Name.ToLowerInvariant().Replace(" ", "-").Replace("ã", "a").Replace("ç", "c").Replace("õ", "o");

        var category = new AssetCategory
        {
            Name = request.Name,
            Slug = slug,
            Description = request.Description,
        };

        _context.AssetCategories.Add(category);
        await _context.SaveChangesAsync(ct);

        return Result<AssetCategoryResponse>.Success(new AssetCategoryResponse(
            category.Id, category.Name, category.Slug, category.CreatedAt));
    }
}
