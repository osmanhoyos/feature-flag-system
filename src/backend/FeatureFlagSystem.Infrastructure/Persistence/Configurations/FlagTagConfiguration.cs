using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UnoSquare.FeatureFlagSystem.Domain.Entities;

namespace UnoSquare.FeatureFlagSystem.Infrastructure.Persistence.Configurations;

/// <summary>
/// Entity configuration for FlagTag (many-to-many)
/// </summary>
public class FlagTagConfiguration : IEntityTypeConfiguration<FeatureFlagTag>
{
    public void Configure(EntityTypeBuilder<FeatureFlagTag> builder)
    {
        builder.ToTable("FlagTags");

        builder.HasKey(ft => ft.Id);

        builder.Property(ft => ft.FlagId)
            .IsRequired();

        builder.Property(ft => ft.TagId)
            .IsRequired();

        builder.Property(ft => ft.CreatedAt)
            .IsRequired();

        builder.HasOne(ft => ft.FeatureFlag)
            .WithMany(f => f.Tags)
            .HasForeignKey(ft => ft.FlagId);

        builder.HasOne(ft => ft.Tag)
            .WithMany(t => t.FlagTags)
            .HasForeignKey(ft => ft.TagId);

        builder.HasIndex(ft => new { ft.FlagId, ft.TagId })
            .IsUnique();
    }
}
