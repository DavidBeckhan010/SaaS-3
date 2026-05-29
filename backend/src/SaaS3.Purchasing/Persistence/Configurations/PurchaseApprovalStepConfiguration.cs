using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaaS3.Purchasing.Domain.Entities;

namespace SaaS3.Purchasing.Persistence.Configurations;

public class PurchaseApprovalStepConfiguration : IEntityTypeConfiguration<PurchaseApprovalStep>
{
    public void Configure(EntityTypeBuilder<PurchaseApprovalStep> builder)
    {
        builder.ToTable("PurchaseApprovalSteps");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(s => s.Comments).HasMaxLength(500);
    }
}
