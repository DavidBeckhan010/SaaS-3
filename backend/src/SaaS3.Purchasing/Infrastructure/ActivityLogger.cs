using Microsoft.EntityFrameworkCore;
using SaaS3.Core.Domain.Entities;
using SaaS3.Core.Persistence;

namespace SaaS3.Purchasing.Infrastructure;

public class ActivityLogger
{
    private readonly CoreDbContext _coreContext;

    public ActivityLogger(CoreDbContext coreContext)
    {
        _coreContext = coreContext;
    }

    public async Task LogAsync(
        Guid? userId,
        string action,
        string module,
        string entityType,
        string entityId,
        CancellationToken ct = default)
    {
        var auditLog = new AuditLog
        {
            UserId = userId,
            Action = action,
            Entity = module,
            EntityId = entityId,
            Timestamp = DateTime.UtcNow,
        };

        _coreContext.AuditLogs.Add(auditLog);
        await _coreContext.SaveChangesAsync(ct);
    }
}
