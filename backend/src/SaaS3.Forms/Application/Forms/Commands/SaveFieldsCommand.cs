using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Forms.Persistence;

namespace SaaS3.Forms.Application.Forms.Commands;

public sealed record SaveSchemaCommand(Guid FormId, string SchemaJson)
    : ICommand<Result<bool>>;

public sealed class SaveSchemaValidator : AbstractValidator<SaveSchemaCommand>
{
    public SaveSchemaValidator()
    {
        RuleFor(x => x.FormId).NotEmpty();
        RuleFor(x => x.SchemaJson).NotEmpty().WithMessage("Schema JSON is required");
    }
}

public sealed class SaveSchemaHandler : IRequestHandler<SaveSchemaCommand, Result<bool>>
{
    private readonly FormsDbContext _context;

    public SaveSchemaHandler(FormsDbContext context) => _context = context;

    public async Task<Result<bool>> Handle(SaveSchemaCommand request, CancellationToken ct)
    {
        var form = await _context.Forms
            .FirstOrDefaultAsync(f => f.Id == request.FormId, ct);

        if (form is null)
            return Result<bool>.Failure(Error.NotFound("Form"));

        form.SchemaJson = request.SchemaJson;

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
