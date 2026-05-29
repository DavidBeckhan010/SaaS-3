using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Forms.Domain.Entities;
using SaaS3.Forms.Persistence;
using System.Text.Json;

namespace SaaS3.Forms.Application.Submissions.Commands;

public sealed record SubmitFormCommand(
    Guid FormId, Dictionary<string, string> Values,
    Guid? UserId, string? IpAddress
) : ICommand<Result<Guid>>;

public sealed class SubmitFormValidator : AbstractValidator<SubmitFormCommand>
{
    public SubmitFormValidator()
    {
        RuleFor(x => x.FormId).NotEmpty();
        RuleFor(x => x.Values).NotEmpty();
    }
}

public sealed class SubmitFormHandler : IRequestHandler<SubmitFormCommand, Result<Guid>>
{
    private readonly FormsDbContext _context;

    public SubmitFormHandler(FormsDbContext context) => _context = context;

    public async Task<Result<Guid>> Handle(SubmitFormCommand request, CancellationToken ct)
    {
        var form = await _context.Forms
            .FirstOrDefaultAsync(f => f.Id == request.FormId, ct);

        if (form is null)
            return Result<Guid>.Failure(Error.NotFound("Form"));

        if (form.Status != Domain.Enums.FormStatus.Published)
            return Result<Guid>.Failure(Error.Validation("Formulário não está publicado"));

        // Server-side validation
        var validationErrors = FormValidator.Validate(form.SchemaJson, request.Values);
        if (validationErrors.Count != 0)
        {
            var errorMessages = string.Join("; ", validationErrors.Select(e => e.Message));
            return Result<Guid>.Failure(Error.Validation(errorMessages));
        }

        var submission = new FormSubmission
        {
            FormId = form.Id,
            UserId = request.UserId,
            IpAddress = request.IpAddress,
            AnswersJson = JsonSerializer.Serialize(request.Values),
        };

        _context.Submissions.Add(submission);
        await _context.SaveChangesAsync(ct);

        return Result<Guid>.Success(submission.Id);
    }
}
