using SaaS3.BuildingBlocks.Domain;
using SaaS3.Forms.Domain.Enums;

namespace SaaS3.Forms.Domain.Entities;

public class FormField : BaseEntity
{
    public Guid FormId { get; set; }
    public Form Form { get; set; } = null!;

    public string Label { get; set; } = string.Empty;
    public string? Placeholder { get; set; }
    public string? HelpText { get; set; }
    public FieldType Type { get; set; } = FieldType.Text;
    public bool Required { get; set; }
    public int Order { get; set; }
    public string? Options { get; set; }
    public string? Validation { get; set; }
    public string? Config { get; set; }
    public string? DefaultValue { get; set; }
}
