using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Enums;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.Assets.Commands;

public sealed record AssignAssetCommand(
    Guid Id,
    Guid AssignedToUserId,
    Guid? DepartmentId
) : ICommand<Result<bool>>;

public sealed class AssignAssetHandler : IRequestHandler<AssignAssetCommand, Result<bool>>
{
    private readonly PurchasingDbContext _context;

    public AssignAssetHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(AssignAssetCommand request, CancellationToken ct)
    {
        var asset = await _context.Assets.FirstOrDefaultAsync(a => a.Id == request.Id, ct);
        if (asset is null)
            return Result<bool>.Failure(Error.NotFound("Ativo não encontrado"));

        if (asset.Status != AssetStatus.Available)
            return Result<bool>.Failure(Error.Validation("Apenas ativos disponíveis podem ser atribuídos"));

        asset.Status = AssetStatus.Assigned;
        asset.AssignedToUserId = request.AssignedToUserId;
        asset.DepartmentId = request.DepartmentId;
        asset.AssignedAt = DateTime.UtcNow;
        asset.ReturnedAt = null;

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
