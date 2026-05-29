namespace SaaS3.Core.Presentation.DTOs.Departments;

public sealed record DepartmentResponse(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    string? Parent,
    string? Manager,
    int UserCount
);
