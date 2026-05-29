using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaaS3.Workflows.Domain.Entities;

namespace SaaS3.Workflows.Persistence.Configurations;

public class WorkflowExecutionLogConfiguration : IEntityTypeConfiguration<WorkflowExecutionLog>
{
    public void Configure(EntityTypeBuilder<WorkflowExecutionLog> builder)
    {
        builder.ToTable("WorkflowExecutionLogs");
        builder.HasKey(l => l.Id);

        builder.Property(l => l.Status).HasMaxLength(20).IsRequired();
        builder.Property(l => l.Message).HasMaxLength(2000).IsRequired();
    }
}
