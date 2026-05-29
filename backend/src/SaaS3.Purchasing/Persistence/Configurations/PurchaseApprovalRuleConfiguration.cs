using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaaS3.Purchasing.Domain.Entities;

namespace SaaS3.Purchasing.Persistence.Configurations;

public class PurchaseApprovalRuleConfiguration : IEntityTypeConfiguration<PurchaseApprovalRule>
{
    public void Configure(EntityTypeBuilder<PurchaseApprovalRule> builder)
    {
        builder.ToTable("PurchaseApprovalRules");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Name).HasMaxLength(100).IsRequired();
        builder.Property(r => r.MinAmount).HasPrecision(18, 2);
        builder.Property(r => r.MaxAmount).HasPrecision(18, 2);
        builder.Property(r => r.RequiredRoleId).HasMaxLength(100).IsRequired();
    }
}
