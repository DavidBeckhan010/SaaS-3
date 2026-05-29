namespace SaaS3.Forms.Presentation.DTOs;

public sealed record CreateFormRequest(
    string Name, string? Description, string? Module, bool RequiresAuth = true
);

public sealed record UpdateFormRequest(string Name, string? Description);

public sealed record SaveSchemaRequest(string SchemaJson);

public sealed record SubmitFormRequest(Dictionary<string, string> Values);
