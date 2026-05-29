using SaaS3.BuildingBlocks.Domain;
using SaaS3.Forms.Domain.Enums;

namespace SaaS3.Forms.Domain.Entities;

public class Form : AggregateRoot
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Module { get; set; }
    public int Version { get; set; } = 1;
    public FormStatus Status { get; set; } = FormStatus.Draft;
    public DateTime? PublishedAt { get; set; }
    public Guid? OriginalId { get; set; }
    public bool RequiresAuth { get; set; }
    public bool HasFileUpload { get; set; }
    public string? SchemaJson { get; set; }

    public ICollection<FormSubmission> Submissions { get; set; } = [];
}
