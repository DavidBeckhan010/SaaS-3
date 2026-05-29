using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaaS3.Tasks.Domain.Entities;

namespace SaaS3.Tasks.Persistence.Configurations;

public class TaskChecklistConfiguration : IEntityTypeConfiguration<TaskChecklist>
{
    public void Configure(EntityTypeBuilder<TaskChecklist> builder)
    {
        builder.ToTable("TaskChecklists");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Title).HasMaxLength(500).IsRequired();
    }
}
