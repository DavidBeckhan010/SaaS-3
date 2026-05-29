using MediatR;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Forms.Domain.Entities;
using SaaS3.Forms.Persistence;

namespace SaaS3.Forms.Application.Forms.Commands;

public sealed class CreateFormHandler : ICommandHandler<CreateFormCommand, Result<FormResponse>>
{
    private readonly FormsDbContext _context;

    public CreateFormHandler(FormsDbContext context) => _context = context;

    public async Task<Result<FormResponse>> Handle(CreateFormCommand request, CancellationToken ct)
    {
        var form = new Domain.Entities.Form
        {
            Name = request.Name,
            Description = request.Description,
            Module = request.Module,
            RequiresAuth = request.RequiresAuth,
        };

        _context.Forms.Add(form);
        await _context.SaveChangesAsync(ct);

        return Result<FormResponse>.Success(new FormResponse(
            form.Id, form.Name, form.Description, form.Module,
            form.Version, form.Status.ToString(), 0, form.CreatedAt));
    }
}
