namespace SaaS3.BuildingBlocks.Infrastructure;

public interface ITenantContext
{
    Guid? TenantId { get; }
    void SetTenantId(Guid? tenantId);
}

public class TenantContext : ITenantContext
{
    public Guid? TenantId { get; private set; }

    public void SetTenantId(Guid? tenantId) => TenantId = tenantId;
}
