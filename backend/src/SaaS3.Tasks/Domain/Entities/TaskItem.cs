using SaaS3.BuildingBlocks.Domain;
using SaaS3.Tasks.Domain.Enums;

namespace SaaS3.Tasks.Domain.Entities;

public class TaskItem : AggregateRoot
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskStatusEnum Status { get; set; } = TaskStatusEnum.Pending;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public Guid? AssignedToId { get; set; }
    public Guid CreatedById { get; set; }
    public string? Module { get; set; }
    public Guid? FormId { get; set; }
    public Guid? SubmissionId { get; set; }
    public Guid? ParentTaskId { get; set; }

    public ICollection<TaskChecklist> Checklists { get; set; } = [];
    public ICollection<TaskComment> Comments { get; set; } = [];
}
