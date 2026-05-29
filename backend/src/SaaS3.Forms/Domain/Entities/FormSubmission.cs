using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Forms.Domain.Entities;

public class FormSubmission : BaseEntity
{
    public Guid FormId { get; set; }
    public Form Form { get; set; } = null!;

    public Guid? UserId { get; set; }
    public string? IpAddress { get; set; }
    public string Status { get; set; } = "completed";
    public string? AnswersJson { get; set; }
}
