using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Entities;
using SaaS3.Purchasing.Domain.Enums;
using SaaS3.Purchasing.Persistence;

namespace SaaS3.Purchasing.Application.PurchaseRequests.Commands;

public sealed record CreatePurchaseRequestCommand(
    string Title,
    string? Description,
    PurchasePriority Priority,
    Guid DepartmentId,
    Guid RequestedByUserId,
    string? Justification,
    DateTime? NeededByDate,
    List<CreatePurchaseRequestItemCommand> Items
) : ICommand<Result<PurchaseRequestResponse>>;

public sealed record CreatePurchaseRequestItemCommand(
    string ProductName,
    int Quantity,
    string Unit,
    decimal EstimatedPrice,
    Guid? CategoryId,
    string? Notes
);

public sealed record PurchaseRequestResponse(
    Guid Id,
    string RequestNumber,
    string Title,
    string Status,
    string Priority,
    decimal TotalEstimatedValue,
    DateTime CreatedAt
);

public sealed class CreatePurchaseRequestValidator : AbstractValidator<CreatePurchaseRequestCommand>
{
    public CreatePurchaseRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DepartmentId).NotEmpty();
        RuleFor(x => x.RequestedByUserId).NotEmpty();
        RuleFor(x => x.Items).NotEmpty().WithMessage("Pelo menos um item é obrigatório");
    }
}

public sealed class CreatePurchaseRequestHandler : IRequestHandler<CreatePurchaseRequestCommand, Result<PurchaseRequestResponse>>
{
    private readonly PurchasingDbContext _context;

    public CreatePurchaseRequestHandler(PurchasingDbContext context) => _context = context;

    public async Task<Result<PurchaseRequestResponse>> Handle(CreatePurchaseRequestCommand request, CancellationToken ct)
    {
        var year = DateTime.UtcNow.Year;
        var lastNumber = await _context.PurchaseRequests
            .Where(r => r.RequestNumber.StartsWith($"PC-{year}-"))
            .CountAsync(ct);
        var requestNumber = $"PC-{year}-{(lastNumber + 1):D4}";

        var totalValue = request.Items.Sum(i => i.Quantity * i.EstimatedPrice);

        var purchaseRequest = new PurchaseRequest
        {
            RequestNumber = requestNumber,
            RequestedByUserId = request.RequestedByUserId,
            DepartmentId = request.DepartmentId,
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            Status = PurchaseRequestStatus.Draft,
            TotalEstimatedValue = totalValue,
            Justification = request.Justification,
            NeededByDate = request.NeededByDate,
        };

        foreach (var item in request.Items)
        {
            purchaseRequest.Items.Add(new PurchaseRequestItem
            {
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                Unit = item.Unit,
                EstimatedPrice = item.EstimatedPrice,
                CategoryId = item.CategoryId,
                Notes = item.Notes,
            });
        }

        _context.PurchaseRequests.Add(purchaseRequest);
        await _context.SaveChangesAsync(ct);

        return Result<PurchaseRequestResponse>.Success(new PurchaseRequestResponse(
            purchaseRequest.Id, purchaseRequest.RequestNumber, purchaseRequest.Title,
            purchaseRequest.Status.ToString(), purchaseRequest.Priority.ToString(),
            purchaseRequest.TotalEstimatedValue, purchaseRequest.CreatedAt));
    }
}
