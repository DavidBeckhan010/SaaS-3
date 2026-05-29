using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Enums;

namespace SaaS3.Purchasing.Domain.Entities;

public class InventoryMovement : BaseEntity
{
    public Guid InventoryItemId { get; set; }
    public InventoryItem InventoryItem { get; set; } = null!;
    public InventoryMovementType Type { get; set; }
    public int Quantity { get; set; }
    public int PreviousQuantity { get; set; }
    public int NewQuantity { get; set; }
    public Guid UserId { get; set; }
    public string? Notes { get; set; }
}
