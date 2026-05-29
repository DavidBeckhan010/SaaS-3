using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.AssetCategories.Commands;

public sealed record DeleteAssetCategoryCommand(Guid Id) : ICommand<Result<bool>>;

public sealed class DeleteAssetCategoryHandler : IRequestHandler<DeleteAssetCategoryCommand, Result<bool>>
{
    private readonly PurchasingDbContext _context;

    public DeleteAssetCategoryHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(DeleteAssetCategoryCommand request, CancellationToken ct)
    {
        var category = await _context.AssetCategories.FirstOrDefaultAsync(c => c.Id == request.Id, ct);
        if (category is null)
            return Result<bool>.Failure(Error.NotFound("Categoria não encontrada"));

        _context.AssetCategories.Remove(category);
        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
