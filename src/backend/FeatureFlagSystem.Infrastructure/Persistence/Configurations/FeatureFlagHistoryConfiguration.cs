using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UnoSquare.FeatureFlagSystem.Domain.Entities;

namespace UnoSquare.FeatureFlagSystem.Infrastructure.Persistence.Configurations;

public class FeatureFlagHistoryConfiguration : IEntityTypeConfiguration<FeatureFlagHistory>
{
    public void Configure(EntityTypeBuilder<FeatureFlagHistory> builder)
    {
        builder.ToTable("FeatureFlagHistories");

        builder.HasKey(h => h.Id);

        builder.Property(h => h.FeatureFlagId)
            .IsRequired();

        builder.Property(h => h.ChangeType)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(h => h.PropertyName)
            .HasMaxLength(100);

        builder.Property(h => h.OldValue)
            .HasMaxLength(1000);

        builder.Property(h => h.NewValue)
            .HasMaxLength(1000);

        builder.Property(h => h.ChangedBy)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(h => h.ChangedAt)
            .IsRequired();

        builder.Property(h => h.Details)
            .HasColumnType("nvarchar(max)");

        // Relationship
        builder.HasOne(h => h.FeatureFlag)
            .WithMany(f => f.History)
            .HasForeignKey(h => h.FeatureFlagId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes for performance
        builder.HasIndex(h => h.FeatureFlagId);
        builder.HasIndex(h => h.ChangedBy);
        builder.HasIndex(h => h.ChangedAt);
    }
}
