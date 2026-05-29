using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaaS3.Workflows.Domain.Entities;

namespace SaaS3.Workflows.Persistence.Configurations;

public class WorkflowExecutionConfiguration : IEntityTypeConfiguration<WorkflowExecution>
{
    public void Configure(EntityTypeBuilder<WorkflowExecution> builder)
    {
        builder.ToTable("WorkflowExecutions");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(e => e.TriggeredById).HasMaxLength(100);
        builder.Property(e => e.TriggeredByType).HasMaxLength(50);
        builder.Property(e => e.DurationSeconds);
        builder.Property(e => e.SlaStatus).HasConversion<string>().HasMaxLength(20);

        builder.HasMany(e => e.Logs).WithOne(l => l.Execution).HasForeignKey(l => l.ExecutionId).OnDelete(DeleteBehavior.Cascade);
    }
}
