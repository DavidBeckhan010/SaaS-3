namespace SaaS3.Tasks.Presentation.DTOs;

public sealed record CreateTaskRequest(
    string Title, string? Description, string Priority,
    Guid? AssignedToId, DateTime? DueDate, string? Module
);

public sealed record UpdateTaskRequest(
    string Title, string? Description, string Priority,
    Guid? AssignedToId, DateTime? DueDate
);

public sealed record ChangeStatusRequest(string Status);

public sealed record AddCommentRequest(string Content);

public sealed record ChecklistInput(Guid? Id, string Title, bool IsCompleted, int Order);

public sealed record SaveChecklistRequest(List<ChecklistInput> Items);
