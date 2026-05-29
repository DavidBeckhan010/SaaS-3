namespace SaaS3.Core.Presentation.DTOs.Roles;

public sealed record RoleResponse(Guid Id, string Name, string Slug, string? Description, int UserCount);
