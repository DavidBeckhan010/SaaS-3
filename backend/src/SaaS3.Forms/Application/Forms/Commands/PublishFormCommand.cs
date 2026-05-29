using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Forms.Domain.Enums;
using SaaS3.Forms.Persistence;

namespace SaaS3.Forms.Application.Forms.Commands;

public sealed record PublishFormCommand(Guid Id) : ICommand<Result<FormResponse>>;

public sealed class PublishFormHandler : IRequestHandler<PublishFormCommand, Result<FormResponse>>
{
    private readonly FormsDbContext _context;

    public PublishFormHandler(FormsDbContext context) => _context = context;

    public async Task<Result<FormResponse>> Handle(PublishFormCommand request, CancellationToken ct)
    {
        var form = await _context.Forms
            .FirstOrDefaultAsync(f => f.Id == request.Id, ct);

        if (form is null)
            return Result<FormResponse>.Failure(Error.NotFound("Form"));

        if (string.IsNullOrWhiteSpace(form.SchemaJson))
            return Result<FormResponse>.Failure(Error.Validation("Cannot publish a form with no schema"));

        // Create a new version by copying
        if (form.Status == FormStatus.Published)
        {
            var newVersion = new Domain.Entities.Form
            {
                Name = form.Name,
                Description = form.Description,
                Module = form.Module,
                Version = form.Version + 1,
                OriginalId = form.OriginalId ?? form.Id,
                RequiresAuth = form.RequiresAuth,
                SchemaJson = form.SchemaJson,
            };

            _context.Forms.Add(newVersion);
            await _context.SaveChangesAsync(ct);

            return Result<FormResponse>.Success(new FormResponse(
                newVersion.Id, newVersion.Name, newVersion.Description, newVersion.Module,
                newVersion.Version, FormStatus.Draft.ToString(), 0, newVersion.CreatedAt));
        }

        form.Status = FormStatus.Published;
        form.PublishedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return Result<FormResponse>.Success(new FormResponse(
            form.Id, form.Name, form.Description, form.Module,
            form.Version, form.Status.ToString(), 0, form.CreatedAt));
    }
}
