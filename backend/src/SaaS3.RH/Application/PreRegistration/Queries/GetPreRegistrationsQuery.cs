using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.RH.Persistence;

namespace SaaS3.RH.Application.PreRegistration.Queries;

public sealed record GetPreRegistrationsQuery(string? Status, int Page = 1, int PageSize = 10)
    : IQuery<Result<PagedResult<PreRegistrationListItem>>>;

public sealed record PreRegistrationListItem(
    Guid Id, string Name, string Email, string Status, string Source, DateTime CreatedAt
);

public sealed class GetPreRegistrationsHandler : IRequestHandler<GetPreRegistrationsQuery, Result<PagedResult<PreRegistrationListItem>>>
{
    private readonly RHDbContext _context;

    public GetPreRegistrationsHandler(RHDbContext context) => _context = context;

    public async Task<Result<PagedResult<PreRegistrationListItem>>> Handle(GetPreRegistrationsQuery request, CancellationToken ct)
    {
        var query = _context.PreRegistrations.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Status))
            query = query.Where(p => p.Status.ToString() == request.Status);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new PreRegistrationListItem(
                p.Id, p.Name, p.Email, p.Status.ToString(), p.Source, p.CreatedAt))
            .ToListAsync(ct);

        return Result<PagedResult<PreRegistrationListItem>>.Success(
            new PagedResult<PreRegistrationListItem>(items, total, request.Page, request.PageSize));
    }
}
