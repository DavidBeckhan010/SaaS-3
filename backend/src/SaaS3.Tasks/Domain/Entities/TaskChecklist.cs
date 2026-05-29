using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Tasks.Domain.Entities;

public class TaskChecklist : BaseEntity
{
    public Guid TaskItemId { get; set; }
    public TaskItem TaskItem { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public int Order { get; set; }
}
