using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaaS3.Workflows.Domain.Entities;

namespace SaaS3.Workflows.Persistence.Configurations;

public class WorkflowEdgeConfiguration : IEntityTypeConfiguration<WorkflowEdge>
{
    public void Configure(EntityTypeBuilder<WorkflowEdge> builder)
    {
        builder.ToTable("WorkflowEdges");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Label).HasMaxLength(100);
        builder.Property(e => e.Condition).HasMaxLength(500);
    }
}
