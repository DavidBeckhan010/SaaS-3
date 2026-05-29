using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Forms.Persistence;

namespace SaaS3.Forms.Application.Forms.Queries;

public sealed record GetFormsQuery(string? Module) : IQuery<Result<List<FormListItem>>>;

public sealed record FormListItem(
    Guid Id, string Name, string? Description, string? Module,
    int Version, string Status, int SubmissionCount,
    DateTime CreatedAt, DateTime? PublishedAt
);

public sealed class GetFormsHandler : IRequestHandler<GetFormsQuery, Result<List<FormListItem>>>
{
    private readonly FormsDbContext _context;

    public GetFormsHandler(FormsDbContext context) => _context = context;

    public async Task<Result<List<FormListItem>>> Handle(GetFormsQuery request, CancellationToken ct)
    {
        var query = _context.Forms.Include(f => f.Submissions).AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Module))
            query = query.Where(f => f.Module == request.Module);

        var forms = await query
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => new FormListItem(
                f.Id, f.Name, f.Description, f.Module,
                f.Version, f.Status.ToString(), f.Submissions.Count,
                f.CreatedAt, f.PublishedAt))
            .ToListAsync(ct);

        return Result<List<FormListItem>>.Success(forms);
    }
}
