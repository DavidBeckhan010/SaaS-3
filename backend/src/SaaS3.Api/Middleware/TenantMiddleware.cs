using SaaS3.BuildingBlocks.Infrastructure;
using System.Security.Claims;

namespace SaaS3.Api.Middleware;

public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext)
    {
        // Try to resolve tenant from JWT claim first (authenticated requests)
        var tenantIdClaim = context.User?.FindFirst("tenant_id")?.Value;
        if (Guid.TryParse(tenantIdClaim, out var tenantId))
        {
            tenantContext.SetTenantId(tenantId);
        }
        else
        {
            // Fallback: try X-Tenant-Id header
            var headerTenantId = context.Request.Headers["X-Tenant-Id"].FirstOrDefault();
            if (Guid.TryParse(headerTenantId, out var headerId))
            {
                tenantContext.SetTenantId(headerId);
            }
        }

        await _next(context);
    }
}
