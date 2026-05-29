using SaaS3.Purchasing.Domain.Enums;

namespace SaaS3.Purchasing.Presentation.DTOs;

public sealed record CreatePurchaseRequestRequest(
    string Title,
    string? Description,
    string Priority,
    Guid DepartmentId,
    Guid RequestedByUserId,
    string? Justification,
    DateTime? NeededByDate,
    List<CreatePurchaseRequestItemRequest> Items
);

public sealed record CreatePurchaseRequestItemRequest(
    string ProductName,
    int Quantity,
    string Unit,
    decimal EstimatedPrice,
    Guid? CategoryId,
    string? Notes
);

public sealed record UpdatePurchaseRequestRequest(
    string Title,
    string? Description,
    string Priority,
    string? Justification,
    DateTime? NeededByDate
);

public sealed record ApproveRequest(
    Guid ApproverUserId,
    string? Comments
);

public sealed record RejectRequest(
    Guid ApproverUserId,
    string Reason
);
