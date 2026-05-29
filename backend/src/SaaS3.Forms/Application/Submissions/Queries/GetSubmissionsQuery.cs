using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Forms.Persistence;
using System.Text.Json;

namespace SaaS3.Forms.Application.Submissions.Queries;

public sealed record GetSubmissionsQuery(Guid FormId) : IQuery<Result<List<SubmissionItem>>>;

public sealed record SubmissionItem(
    Guid Id, string SubmittedBy, string Status,
    DateTime CreatedAt, Dictionary<string, string> Values
);

public sealed class GetSubmissionsHandler : IRequestHandler<GetSubmissionsQuery, Result<List<SubmissionItem>>>
{
    private readonly FormsDbContext _context;

    public GetSubmissionsHandler(FormsDbContext context) => _context = context;

    public async Task<Result<List<SubmissionItem>>> Handle(GetSubmissionsQuery request, CancellationToken ct)
    {
        var submissions = await _context.Submissions
            .Where(s => s.FormId == request.FormId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync(ct);

        var items = submissions.Select(s =>
        {
            var values = string.IsNullOrEmpty(s.AnswersJson)
                ? new Dictionary<string, string>()
                : JsonSerializer.Deserialize<Dictionary<string, string>>(s.AnswersJson)
                    ?? new Dictionary<string, string>();

            return new SubmissionItem(
                s.Id,
                s.UserId?.ToString() ?? s.IpAddress ?? "Anonymous",
                s.Status,
                s.CreatedAt,
                values
            );
        }).ToList();

        return Result<List<SubmissionItem>>.Success(items);
    }
}
