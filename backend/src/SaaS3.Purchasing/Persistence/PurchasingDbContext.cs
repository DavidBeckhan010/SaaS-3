using MediatR;
using Microsoft.EntityFrameworkCore;
using SaaS3.BuildingBlocks.Domain;
using SaaS3.Purchasing.Domain.Entities;
using SaaS3.Purchasing.Persistence.Configurations;

namespace SaaS3.Purchasing.Persistence;

public class PurchasingDbContext : DbContext
{
    private readonly IMediator? _mediator;

    public PurchasingDbContext(DbContextOptions<PurchasingDbContext> options, IMediator? mediator = null)
        : base(options) => _mediator = mediator;

    public DbSet<PurchaseRequest> PurchaseRequests => Set<PurchaseRequest>();
    public DbSet<PurchaseRequestItem> PurchaseRequestItems => Set<PurchaseRequestItem>();
    public DbSet<PurchaseCategory> PurchaseCategories => Set<PurchaseCategory>();
    public DbSet<PurchaseApprovalStep> PurchaseApprovalSteps => Set<PurchaseApprovalStep>();
    public DbSet<PurchaseApprovalRule> PurchaseApprovalRules => Set<PurchaseApprovalRule>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<AssetCategory> AssetCategories => Set<AssetCategory>();
    public DbSet<AssetSequence> AssetSequences => Set<AssetSequence>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<InventoryMovement> InventoryMovements => Set<InventoryMovement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new PurchaseRequestConfiguration());
        modelBuilder.ApplyConfiguration(new PurchaseRequestItemConfiguration());
        modelBuilder.ApplyConfiguration(new PurchaseCategoryConfiguration());
        modelBuilder.ApplyConfiguration(new PurchaseApprovalStepConfiguration());
        modelBuilder.ApplyConfiguration(new PurchaseApprovalRuleConfiguration());
        modelBuilder.ApplyConfiguration(new AssetConfiguration());
        modelBuilder.ApplyConfiguration(new AssetCategoryConfiguration());
        modelBuilder.ApplyConfiguration(new AssetSequenceConfiguration());
        modelBuilder.ApplyConfiguration(new InventoryItemConfiguration());
        modelBuilder.ApplyConfiguration(new InventoryMovementConfiguration());
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Modified)
                entry.Entity.UpdatedAt = DateTime.UtcNow;
        }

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
