using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.Assets.Commands;

public sealed record UpdateAssetCommand(
    Guid Id,
    string Name,
    Guid? CategoryId,
    string? SerialNumber,
    DateTime? PurchaseDate,
    decimal? PurchaseValue,
    Guid? DepartmentId,
    string? Location
) : ICommand<Result<bool>>;

public sealed class UpdateAssetValidator : AbstractValidator<UpdateAssetCommand>
{
    public UpdateAssetValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public sealed class UpdateAssetHandler : IRequestHandler<UpdateAssetCommand, Result<bool>>
{
    private readonly PurchasingDbContext _context;

    public UpdateAssetHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(UpdateAssetCommand request, CancellationToken ct)
    {
        var asset = await _context.Assets.FirstOrDefaultAsync(a => a.Id == request.Id, ct);
        if (asset is null)
            return Result<bool>.Failure(Error.NotFound("Ativo não encontrado"));

        asset.Name = request.Name;
        asset.CategoryId = request.CategoryId;
        asset.SerialNumber = request.SerialNumber;
        asset.PurchaseDate = request.PurchaseDate.HasValue
            ? DateTime.SpecifyKind(request.PurchaseDate.Value, DateTimeKind.Utc)
            : (DateTime?)null;
        asset.PurchaseValue = request.PurchaseValue;
        asset.DepartmentId = request.DepartmentId;
        asset.Location = request.Location;

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
