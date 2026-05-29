using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Enums;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.Assets.Commands;

public sealed record DeleteAssetCommand(Guid Id) : ICommand<Result<bool>>;

public sealed class DeleteAssetHandler : IRequestHandler<DeleteAssetCommand, Result<bool>>
{
    private readonly PurchasingDbContext _context;

    public DeleteAssetHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(DeleteAssetCommand request, CancellationToken ct)
    {
        var asset = await _context.Assets.FirstOrDefaultAsync(a => a.Id == request.Id, ct);
        if (asset is null)
            return Result<bool>.Failure(Error.NotFound("Ativo não encontrado"));

        _context.Assets.Remove(asset);
        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
