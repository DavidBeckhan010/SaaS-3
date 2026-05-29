using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SaaS3.Forms.Persistence.Configurations;

public class FormSubmissionConfiguration : IEntityTypeConfiguration<Domain.Entities.FormSubmission>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.FormSubmission> builder)
    {
        builder.ToTable("FormSubmissions");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Status).HasMaxLength(20).IsRequired();
        builder.Property(s => s.IpAddress).HasMaxLength(45);
        builder.Property(s => s.AnswersJson).HasColumnType("jsonb");
    }
}
