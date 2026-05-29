namespace SaaS3.Purchasing.Presentation.DTOs;

public sealed record CreateInventoryItemRequest(
    string Name,
    Guid? CategoryId,
    int MinimumStock,
    string? Location,
    string Unit
);

public sealed record UpdateInventoryItemRequest(
    string Name,
    Guid? CategoryId,
    int MinimumStock,
    string? Location,
    string Unit
);

public sealed record CreateInventoryMovementRequest(
    Guid InventoryItemId,
    string Type,
    int Quantity,
    string? Notes
);
