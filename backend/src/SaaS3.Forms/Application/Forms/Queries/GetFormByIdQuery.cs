using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Forms.Persistence;

namespace SaaS3.Forms.Application.Forms.Queries;

public sealed record GetFormByIdQuery(Guid Id) : IQuery<Result<FormDetailResponse>>;

public sealed record FormDetailResponse(
    Guid Id, string Name, string? Description, string? Module,
    int Version, string Status, DateTime? PublishedAt,
    bool RequiresAuth, string? SchemaJson, DateTime CreatedAt
);

public sealed class GetFormByIdHandler : IRequestHandler<GetFormByIdQuery, Result<FormDetailResponse>>
{
    private readonly FormsDbContext _context;

    public GetFormByIdHandler(FormsDbContext context) => _context = context;

    public async Task<Result<FormDetailResponse>> Handle(GetFormByIdQuery request, CancellationToken ct)
    {
        var form = await _context.Forms
            .FirstOrDefaultAsync(f => f.Id == request.Id, ct);

        if (form is null)
            return Result<FormDetailResponse>.Failure(Error.NotFound("Form"));

        return Result<FormDetailResponse>.Success(new FormDetailResponse(
            form.Id, form.Name, form.Description, form.Module,
            form.Version, form.Status.ToString(), form.PublishedAt,
            form.RequiresAuth, form.SchemaJson, form.CreatedAt));
    }
}
