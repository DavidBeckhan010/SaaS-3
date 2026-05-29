using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Application;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.RH.Persistence;

namespace SaaS3.RH.Application.Birthdays.Queries;

public sealed record GetBirthdaysQuery(int? Month) : IQuery<Result<List<BirthdayItem>>>;

public sealed record BirthdayItem(Guid Id, string Name, string? Department, DateTime BirthDate, int DaysUntilBirthday);

public sealed class GetBirthdaysHandler : IRequestHandler<GetBirthdaysQuery, Result<List<BirthdayItem>>>
{
    private readonly RHDbContext _context;

    public GetBirthdaysHandler(RHDbContext context) => _context = context;

    public async Task<Result<List<BirthdayItem>>> Handle(GetBirthdaysQuery request, CancellationToken ct)
    {
        var month = request.Month ?? DateTime.UtcNow.Month;

        var employees = await _context.Employees
            .Where(e => e.BirthDate != null && e.BirthDate.Value.Month == month && e.Status == Domain.Enums.EmployeeStatus.Active)
            .ToListAsync(ct);

        var items = employees.Select(e =>
        {
            var today = DateTime.UtcNow;
            var nextBirthday = new DateTime(today.Year, e.BirthDate!.Value.Month, e.BirthDate.Value.Day);
            if (nextBirthday < today) nextBirthday = nextBirthday.AddYears(1);
            var daysUntil = (nextBirthday - today).Days;

            return new BirthdayItem(e.Id, e.Name, null, e.BirthDate.Value, daysUntil);
        }).OrderBy(b => b.DaysUntilBirthday).ToList();

        return Result<List<BirthdayItem>>.Success(items);
    }
}
