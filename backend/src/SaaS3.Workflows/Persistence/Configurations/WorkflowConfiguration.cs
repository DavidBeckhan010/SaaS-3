using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaaS3.Workflows.Domain.Entities;

namespace SaaS3.Workflows.Persistence.Configurations;

public class WorkflowConfiguration : IEntityTypeConfiguration<Domain.Entities.Workflow>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Workflow> builder)
    {
        builder.ToTable("Workflows");
        builder.HasKey(w => w.Id);

        builder.Property(w => w.Name).HasMaxLength(200).IsRequired();
        builder.Property(w => w.Description).HasMaxLength(1000);
        builder.Property(w => w.Module).HasMaxLength(50);
        builder.Property(w => w.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(w => w.Version).IsRequired();
        builder.Property(w => w.SlaExpectedMinutes);
        builder.Property(w => w.SlaWarningMinutes);

        builder.HasMany(w => w.Nodes).WithOne(n => n.Workflow).HasForeignKey(n => n.WorkflowId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(w => w.Edges).WithOne(e => e.Workflow).HasForeignKey(e => e.WorkflowId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(w => w.Executions).WithOne(e => e.Workflow).HasForeignKey(e => e.WorkflowId).OnDelete(DeleteBehavior.Cascade);
    }
}
