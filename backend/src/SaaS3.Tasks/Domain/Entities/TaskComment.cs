using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Tasks.Domain.Entities;

public class TaskComment : BaseEntity
{
    public Guid TaskItemId { get; set; }
    public TaskItem TaskItem { get; set; } = null!;
    public string Content { get; set; } = string.Empty;
    public Guid UserId { get; set; }
}
