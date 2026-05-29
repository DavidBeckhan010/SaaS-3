using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Forms.Domain.Entities;

public class FormFieldValue : BaseEntity
{
    public Guid SubmissionId { get; set; }
    public FormSubmission Submission { get; set; } = null!;

    public Guid FieldId { get; set; }
    public string Value { get; set; } = string.Empty;
}
