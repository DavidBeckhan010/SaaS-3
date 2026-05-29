using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaaS3.RH.Domain.Entities;

namespace SaaS3.RH.Persistence.Configurations;

public class OnboardingTemplateConfiguration : IEntityTypeConfiguration<OnboardingTemplate>
{
    public void Configure(EntityTypeBuilder<OnboardingTemplate> builder)
    {
        builder.ToTable("OnboardingTemplates");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Name).HasMaxLength(200).IsRequired();
        builder.HasMany(t => t.Steps).WithOne(s => s.Template).HasForeignKey(s => s.TemplateId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class OnboardingStepConfiguration : IEntityTypeConfiguration<OnboardingStep>
{
    public void Configure(EntityTypeBuilder<OnboardingStep> builder)
    {
        builder.ToTable("OnboardingSteps");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Title).HasMaxLength(200).IsRequired();
    }
}

public class OnboardingAssignmentConfiguration : IEntityTypeConfiguration<OnboardingAssignment>
{
    public void Configure(EntityTypeBuilder<OnboardingAssignment> builder)
    {
        builder.ToTable("OnboardingAssignments");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
        builder.HasMany(a => a.StepProgress).WithOne(sp => sp.Assignment).HasForeignKey(sp => sp.AssignmentId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class OnboardingStepProgressConfiguration : IEntityTypeConfiguration<OnboardingStepProgress>
{
    public void Configure(EntityTypeBuilder<OnboardingStepProgress> builder)
    {
        builder.ToTable("OnboardingStepProgress");
        builder.HasKey(sp => sp.Id);
        builder.Property(sp => sp.Status).HasConversion<string>().HasMaxLength(20);
    }
}
