using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Enums;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.Assets.Commands;

public sealed record ReturnAssetCommand(Guid Id) : ICommand<Result<bool>>;

public sealed class ReturnAssetHandler : IRequestHandler<ReturnAssetCommand, Result<bool>>
{
    private readonly PurchasingDbContext _context;

    public ReturnAssetHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(ReturnAssetCommand request, CancellationToken ct)
    {
        var asset = await _context.Assets.FirstOrDefaultAsync(a => a.Id == request.Id, ct);
        if (asset is null)
            return Result<bool>.Failure(Error.NotFound("Ativo não encontrado"));

        if (asset.Status != AssetStatus.Assigned)
            return Result<bool>.Failure(Error.Validation("Apenas ativos atribuídos podem ser devolvidos"));

        asset.Status = AssetStatus.Available;
        asset.AssignedToUserId = null;
        asset.ReturnedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
