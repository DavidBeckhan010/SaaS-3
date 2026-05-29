using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SaaS3.Forms.Persistence.Configurations;

public class FormConfiguration : IEntityTypeConfiguration<Domain.Entities.Form>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Form> builder)
    {
        builder.ToTable("Forms");
        builder.HasKey(f => f.Id);

        builder.Property(f => f.Name).HasMaxLength(200).IsRequired();
        builder.Property(f => f.Description).HasMaxLength(1000);
        builder.Property(f => f.Module).HasMaxLength(50);
        builder.Property(f => f.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(f => f.Version).IsRequired();
        builder.Property(f => f.SchemaJson).HasColumnType("jsonb");

        builder.HasMany(f => f.Submissions)
            .WithOne(s => s.Form)
            .HasForeignKey(s => s.FormId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
