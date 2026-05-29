using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.RH.Domain.Entities;

namespace SaaS3.RH.Persistence;

public class RHDbContext : DbContext
{
    private readonly IPublisher _publisher;

    public RHDbContext(DbContextOptions<RHDbContext> options, IPublisher publisher)
        : base(options)
    {
        _publisher = publisher;
    }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<PreRegistration> PreRegistrations => Set<PreRegistration>();
    public DbSet<OnboardingTemplate> OnboardingTemplates => Set<OnboardingTemplate>();
    public DbSet<OnboardingStep> OnboardingSteps => Set<OnboardingStep>();
    public DbSet<OnboardingAssignment> OnboardingAssignments => Set<OnboardingAssignment>();
    public DbSet<OnboardingStepProgress> OnboardingStepProgress => Set<OnboardingStepProgress>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RHDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Modified)
                entry.Entity.UpdatedAt = DateTime.UtcNow;
        }

        var domainEvents = ChangeTracker.Entries<BaseEntity>()
            .Where(e => e.Entity.DomainEvents.Count != 0)
            .SelectMany(e => e.Entity.DomainEvents)
            .ToList();

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            entry.Entity.ClearDomainEvents();

        var result = await base.SaveChangesAsync(ct);

        foreach (var domainEvent in domainEvents)
            await _publisher.Publish(domainEvent, ct);

        return result;
    }
}
