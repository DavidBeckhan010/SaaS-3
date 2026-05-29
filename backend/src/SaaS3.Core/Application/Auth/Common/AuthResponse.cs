namespace SaaS3.Core.Application.Auth.Common;

public sealed record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt,
    UserInfo User,
    TenantInfo? Tenant
);

public sealed record UserInfo(
    Guid Id,
    string Name,
    string Email,
    string Role
);

public sealed record TenantInfo(
    Guid Id,
    string Name,
    string Slug
);
