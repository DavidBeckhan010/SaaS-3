using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Workflows.Domain.Entities;
using SaaS3.Workflows.Persistence.Configurations;

namespace SaaS3.Workflows.Persistence;

public class WorkflowsDbContext : DbContext
{
    private readonly IMediator? _mediator;

    public WorkflowsDbContext(DbContextOptions<WorkflowsDbContext> options, IMediator? mediator = null)
        : base(options) => _mediator = mediator;

    public DbSet<Domain.Entities.Workflow> Workflows => Set<Domain.Entities.Workflow>();
    public DbSet<WorkflowNode> Nodes => Set<WorkflowNode>();
    public DbSet<WorkflowEdge> Edges => Set<WorkflowEdge>();
    public DbSet<WorkflowExecution> Executions => Set<WorkflowExecution>();
    public DbSet<WorkflowExecutionLog> Logs => Set<WorkflowExecutionLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new WorkflowConfiguration());
        modelBuilder.ApplyConfiguration(new WorkflowNodeConfiguration());
        modelBuilder.ApplyConfiguration(new WorkflowEdgeConfiguration());
        modelBuilder.ApplyConfiguration(new WorkflowExecutionConfiguration());
        modelBuilder.ApplyConfiguration(new WorkflowExecutionLogConfiguration());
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
                if (_mediator is not null)
                    await _mediator.Publish(domainEvent, ct);
        }
        return result;
    }
}
