namespace SaaS3.Purchasing.Presentation.DTOs;

public sealed record CreateAssetRequest(
    string Name,
    Guid? CategoryId,
    string? SerialNumber,
    DateTime? PurchaseDate,
    decimal? PurchaseValue,
    Guid? DepartmentId,
    string? Location
);

public sealed record UpdateAssetRequest(
    string Name,
    Guid? CategoryId,
    string? SerialNumber,
    DateTime? PurchaseDate,
    decimal? PurchaseValue,
    Guid? DepartmentId,
    string? Location
);

public sealed record AssignAssetRequest(
    Guid AssignedToUserId,
    Guid? DepartmentId
);

public sealed record CreateAssetCategoryRequest(
    string Name,
    string? Description
);
