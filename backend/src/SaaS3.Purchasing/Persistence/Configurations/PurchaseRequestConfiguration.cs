using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaaS3.Purchasing.Domain.Entities;

namespace SaaS3.Purchasing.Persistence.Configurations;

public class PurchaseRequestConfiguration : IEntityTypeConfiguration<PurchaseRequest>
{
    public void Configure(EntityTypeBuilder<PurchaseRequest> builder)
    {
        builder.ToTable("PurchaseRequests");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.RequestNumber).HasMaxLength(20).IsRequired();
        builder.HasIndex(r => r.RequestNumber).IsUnique();
        builder.Property(r => r.Title).HasMaxLength(200).IsRequired();
        builder.Property(r => r.Description).HasMaxLength(2000);
        builder.Property(r => r.Priority).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(r => r.TotalEstimatedValue).HasPrecision(18, 2);
        builder.Property(r => r.Justification).HasMaxLength(1000);
        builder.Property(r => r.RejectedReason).HasMaxLength(500);

        builder.HasMany(r => r.Items).WithOne(i => i.PurchaseRequest).HasForeignKey(i => i.PurchaseRequestId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(r => r.ApprovalSteps).WithOne(s => s.PurchaseRequest).HasForeignKey(s => s.PurchaseRequestId).OnDelete(DeleteBehavior.Cascade);
    }
}
