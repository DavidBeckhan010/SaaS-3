using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.RH.Persistence;

namespace SaaS3.RH.Application.Employees.Queries;

public sealed record GetEmployeesQuery(
    string? Search, string? Status, string? Type,
    Guid? DepartmentId, int Page = 1, int PageSize = 10
) : IQuery<Result<PagedResult<EmployeeListItem>>>;

public sealed record EmployeeListItem(
    Guid Id, string Name, string Email, string? Document,
    string? Phone, string Type, string Status, string? Department,
    string? Manager, DateTime? HireDate, DateTime CreatedAt
);

public sealed class GetEmployeesHandler : IRequestHandler<GetEmployeesQuery, Result<PagedResult<EmployeeListItem>>>
{
    private readonly RHDbContext _context;

    public GetEmployeesHandler(RHDbContext context)
    {
        _context = context;
    }

    public async Task<Result<PagedResult<EmployeeListItem>>> Handle(GetEmployeesQuery request, CancellationToken ct)
    {
        var query = _context.Employees.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
            query = query.Where(e => e.Name.Contains(request.Search) || e.Email.Contains(request.Search));

        if (!string.IsNullOrWhiteSpace(request.Status))
            query = query.Where(e => e.Status.ToString() == request.Status);

        if (!string.IsNullOrWhiteSpace(request.Type))
            query = query.Where(e => e.Type.ToString() == request.Type);

        if (request.DepartmentId.HasValue)
            query = query.Where(e => e.DepartmentId == request.DepartmentId);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(e => e.Name)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(e => new EmployeeListItem(
                e.Id, e.Name, e.Email, e.Document, e.Phone,
                e.Type.ToString(), e.Status.ToString(),
                "", "", e.HireDate, e.CreatedAt))
            .ToListAsync(ct);

        return Result<PagedResult<EmployeeListItem>>.Success(
            new PagedResult<EmployeeListItem>(items, total, request.Page, request.PageSize));
    }
}
