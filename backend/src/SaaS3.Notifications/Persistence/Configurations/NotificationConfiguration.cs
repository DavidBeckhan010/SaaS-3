using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaaS3.Notifications.Domain.Entities;

namespace SaaS3.Notifications.Persistence.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");
        builder.HasKey(n => n.Id);

        builder.Property(n => n.Title).HasMaxLength(200).IsRequired();
        builder.Property(n => n.Message).HasMaxLength(2000).IsRequired();
        builder.Property(n => n.Type).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(n => n.Module).HasMaxLength(50);
        builder.Property(n => n.ActionUrl).HasMaxLength(500);

        builder.HasIndex(n => new { n.UserId, n.IsRead });
    }
}
