using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Tasks.Domain.Entities;
using SaaS3.Tasks.Persistence.Configurations;

namespace SaaS3.Tasks.Persistence;

public class TasksDbContext : DbContext
{
    private readonly IMediator? _mediator;

    public TasksDbContext(DbContextOptions<TasksDbContext> options, IMediator? mediator = null)
        : base(options) => _mediator = mediator;

    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<TaskComment> Comments => Set<TaskComment>();
    public DbSet<TaskChecklist> Checklists => Set<TaskChecklist>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new TaskConfiguration());
        modelBuilder.ApplyConfiguration(new TaskCommentConfiguration());
        modelBuilder.ApplyConfiguration(new TaskChecklistConfiguration());
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        var domainEntities = ChangeTracker.Entries<AggregateRoot>()
            .Where(e => e.Entity.DomainEvents.Count != 0).ToList();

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
