using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaaS3.Purchasing.Domain.Entities;

namespace SaaS3.Purchasing.Persistence.Configurations;

public class AssetSequenceConfiguration : IEntityTypeConfiguration<AssetSequence>
{
    public void Configure(EntityTypeBuilder<AssetSequence> builder)
    {
        builder.ToTable("AssetSequences");
        builder.HasKey(s => s.Id);

        builder.HasIndex(s => s.Year).IsUnique();
    }
}
