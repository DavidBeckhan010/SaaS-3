using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Purchasing.Domain.Entities;

public class PurchaseApprovalRule : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public decimal MinAmount { get; set; }
    public decimal MaxAmount { get; set; }
    public Guid? DepartmentId { get; set; }
    public string RequiredRoleId { get; set; } = string.Empty;
    public int Order { get; set; }
}
