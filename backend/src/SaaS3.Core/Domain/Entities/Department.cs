using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Core.Domain.Entities;

public class Department : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }

    public Guid? ParentId { get; set; }
    public Department? Parent { get; set; }
    public ICollection<Department> Children { get; set; } = [];

    public Guid? ManagerId { get; set; }
    public User? Manager { get; set; }

    public ICollection<User> Users { get; set; } = [];
}
