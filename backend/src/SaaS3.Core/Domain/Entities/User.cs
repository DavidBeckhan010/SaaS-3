using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Core.Domain.Entities;

public class User : AggregateRoot
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? AvatarUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }

    public Guid? DepartmentId { get; set; }
    public Department? Department { get; set; }

    public Guid? RoleId { get; set; }
    public Role? Role { get; set; }

    public ICollection<UserPermission> UserPermissions { get; set; } = [];
}

public class UserPermission
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Permission { get; set; } = string.Empty;
}
