using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Forms.Persistence;

namespace SaaS3.Forms.Application.Forms.Commands;

public sealed class UpdateFormHandler : ICommandHandler<UpdateFormCommand, Result<FormResponse>>
{
    private readonly FormsDbContext _context;

    public UpdateFormHandler(FormsDbContext context) => _context = context;

    public async Task<Result<FormResponse>> Handle(UpdateFormCommand request, CancellationToken ct)
    {
        var form = await _context.Forms
            .FirstOrDefaultAsync(f => f.Id == request.Id, ct);

        if (form is null)
            return Result<FormResponse>.Failure(Error.NotFound("Form"));

        form.Name = request.Name;
        form.Description = request.Description;

        await _context.SaveChangesAsync(ct);

        return Result<FormResponse>.Success(new FormResponse(
            form.Id, form.Name, form.Description, form.Module,
            form.Version, form.Status.ToString(), 0, form.CreatedAt));
    }
}
