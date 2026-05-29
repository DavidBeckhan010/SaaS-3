namespace SaaS3.Core.Presentation.DTOs.Users;

public sealed record UserResponse(
    Guid Id,
    string Name,
    string Email,
    string? Phone,
    string? Department,
    string? Role,
    bool IsActive,
    DateTime CreatedAt
);

public sealed record CreateUserRequest(
    string Name,
    string Email,
    string Password,
    string? Phone,
    Guid? DepartmentId,
    Guid? RoleId
);
