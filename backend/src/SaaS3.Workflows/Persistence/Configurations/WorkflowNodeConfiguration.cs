using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaaS3.Workflows.Domain.Entities;

namespace SaaS3.Workflows.Persistence.Configurations;

public class WorkflowNodeConfiguration : IEntityTypeConfiguration<WorkflowNode>
{
    public void Configure(EntityTypeBuilder<WorkflowNode> builder)
    {
        builder.ToTable("WorkflowNodes");
        builder.HasKey(n => n.Id);

        builder.Property(n => n.Label).HasMaxLength(200).IsRequired();
        builder.Property(n => n.Type).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(n => n.Config).HasColumnType("text");
    }
}
