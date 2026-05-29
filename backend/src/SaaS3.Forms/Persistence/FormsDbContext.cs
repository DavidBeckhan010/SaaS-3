using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Forms.Persistence.Configurations;

namespace SaaS3.Forms.Persistence;

public class FormsDbContext : DbContext
{
    private readonly IMediator? _mediator;

    public FormsDbContext(DbContextOptions<FormsDbContext> options, IMediator? mediator = null)
        : base(options)
    {
        _mediator = mediator;
    }

    public DbSet<Domain.Entities.Form> Forms => Set<Domain.Entities.Form>();
    public DbSet<Domain.Entities.FormSubmission> Submissions => Set<Domain.Entities.FormSubmission>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new FormConfiguration());
        modelBuilder.ApplyConfiguration(new FormSubmissionConfiguration());
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        var domainEntities = ChangeTracker.Entries<AggregateRoot>()
            .Where(e => e.Entity.DomainEvents.Count != 0)
            .ToList();

        var result = await base.SaveChangesAsync(ct);

        foreach (var entity in domainEntities)
        {
            var events = entity.Entity.DomainEvents.ToList();
            entity.Entity.ClearDomainEvents();
            foreach (var domainEvent in events)
            {
                if (_mediator is not null)
                    await _mediator.Publish(domainEvent, ct);
            }
        }

        return result;
    }
}
